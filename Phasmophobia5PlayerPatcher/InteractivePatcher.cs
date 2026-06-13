using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

namespace Phasmophobia5PlayerPatcher
{
    class InteractivePatcher
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        const uint PAGE_EXECUTE_READWRITE = 0x40;

        static IntPtr processHandle;
        static Process gameProcess;
        static IntPtr gameAssemblyBase;

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Phasmophobia 5-Player Interactive Patcher");
            Console.WriteLine("========================================");
            Console.WriteLine();

            // Wait for game
            Console.WriteLine("[1/3] Waiting for game...");
            while (gameProcess == null)
            {
                var processes = Process.GetProcessesByName("Phasmophobia");
                if (processes.Length > 0) gameProcess = processes[0];
                else Thread.Sleep(1000);
            }
            Console.WriteLine($"[OK] Game found! PID: {gameProcess.Id}");

            // Open process
            Console.WriteLine("[2/3] Opening process...");
            processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Failed! Run as Administrator!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("[OK] Process opened.");

            // Find GameAssembly
            Console.WriteLine("[3/3] Finding GameAssembly.dll...");
            gameAssemblyBase = GetModuleBaseAddress(gameProcess, "GameAssembly.dll");
            if (gameAssemblyBase == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] GameAssembly.dll not found!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine($"[OK] GameAssembly.dll: 0x{gameAssemblyBase.ToInt64():X}");

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("READY - Interactive Mode");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("Instructions:");
            Console.WriteLine("1. Go to game, enter 'Create Game' screen");
            Console.WriteLine("2. Fill in room settings (but don't create yet)");
            Console.WriteLine("3. Press SPACE here to scan memory");
            Console.WriteLine("4. Immediately create the room in game");
            Console.WriteLine("5. Check if 5 players can join");
            Console.WriteLine();
            Console.WriteLine("Press SPACE when ready...");

            while (true)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Spacebar)
                {
                    Console.WriteLine();
                    Console.WriteLine("[*] Scanning NOW! Create room in game immediately!");
                    ScanAndPatch();
                    Console.WriteLine();
                    Console.WriteLine("Press SPACE to scan again, or Ctrl+C to exit.");
                }

                if (gameProcess.HasExited) break;
                Thread.Sleep(100);
            }
        }

        static void ScanAndPatch()
        {
            Console.WriteLine("[*] Reading GameAssembly memory...");

            // Read smaller chunk for testing
            int chunkSize = 50 * 1024 * 1024; // 50MB
            byte[] buffer = new byte[chunkSize];
            int bytesRead;

            if (!ReadProcessMemory(processHandle, gameAssemblyBase, buffer, chunkSize, out bytesRead))
            {
                Console.WriteLine($"[ERROR] Failed to read memory! Error code: {Marshal.GetLastWin32Error()}");
                return;
            }

            Console.WriteLine($"[OK] Read {bytesRead / 1024 / 1024}MB of memory");

            // Find all instances of value 4
            List<int> positions = new List<int>();
            for (int i = 0; i < bytesRead; i++)
            {
                if (buffer[i] == 4) positions.Add(i);
            }

            Console.WriteLine($"[*] Found {positions.Count} bytes with value 4");

            if (positions.Count == 0)
            {
                Console.WriteLine("[WARNING] No bytes with value 4 found!");
                Console.WriteLine("[INFO] This might mean the room hasn't been created yet.");
                return;
            }

            // Filter: look for 0x12 (offset) before the 4
            List<int> candidates = new List<int>();
            foreach (var pos in positions)
            {
                if (pos >= 2)
                {
                    if (buffer[pos - 1] == 0x12 || buffer[pos - 2] == 0x12)
                    {
                        candidates.Add(pos);
                    }
                }
            }

            Console.WriteLine($"[*] Found {candidates.Count} candidates with offset 0x12");

            if (candidates.Count > 0)
            {
                Console.WriteLine("[*] Patching candidates...");
                int patched = 0;

                foreach (var pos in candidates)
                {
                    IntPtr address = gameAssemblyBase + pos;
                    Console.WriteLine($"[*] Patching 0x{address.ToInt64():X}");

                    VirtualProtectEx(processHandle, address, (UIntPtr)1, PAGE_EXECUTE_READWRITE, out uint oldProtect);

                    byte[] newValue = new byte[] { 5 };
                    if (WriteProcessMemory(processHandle, address, newValue, 1, out int written))
                    {
                        patched++;
                        Console.WriteLine($"    [OK] Patched!");
                    }

                    VirtualProtectEx(processHandle, address, (UIntPtr)1, oldProtect, out _);
                }

                Console.WriteLine();
                Console.WriteLine($"[OK] Patched {patched} locations!");
                Console.WriteLine("[*] Try to join with 5 players now!");
            }
            else
            {
                Console.WriteLine("[WARNING] No candidates found with offset pattern.");
                Console.WriteLine("[INFO] Try scanning right when you click 'Create' button.");
            }
        }

        static IntPtr GetModuleBaseAddress(Process process, string moduleName)
        {
            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    if (module.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                        return module.BaseAddress;
                }
            }
            catch { }
            return IntPtr.Zero;
        }
    }
}
