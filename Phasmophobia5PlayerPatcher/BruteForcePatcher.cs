using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

namespace Phasmophobia5PlayerPatcher
{
    class BruteForcePatcher
    {
        // Windows API
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll")]
        static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern int VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, uint dwLength);

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        const uint PAGE_EXECUTE_READWRITE = 0x40;
        const uint PAGE_READWRITE = 0x04;
        const uint PAGE_READONLY = 0x02;
        const uint MEM_COMMIT = 0x1000;

        static IntPtr processHandle;
        static Process gameProcess;
        static List<IntPtr> foundAddresses = new List<IntPtr>();

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Phasmophobia 5-Player BRUTE FORCE Patcher");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("This version scans ALL memory for value 4");
            Console.WriteLine("and changes it to 5 when you create a room.");
            Console.WriteLine();

            // Wait for game
            Console.WriteLine("[1/4] Waiting for Phasmophobia.exe...");
            while (gameProcess == null)
            {
                var processes = Process.GetProcessesByName("Phasmophobia");
                if (processes.Length > 0)
                {
                    gameProcess = processes[0];
                }
                else
                {
                    Thread.Sleep(1000);
                    Console.Write(".");
                }
            }

            Console.WriteLine($"\n[OK] Game found! PID: {gameProcess.Id}");

            Console.WriteLine("[2/4] Opening process...");
            processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Failed to open process! Run as Administrator!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("[OK] Process opened.");

            Console.WriteLine("[3/4] Waiting for game to load (20 seconds)...");
            Thread.Sleep(20000);

            Console.WriteLine("[4/4] Starting continuous monitoring...");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("ACTIVE - Keep this window open!");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("Instructions:");
            Console.WriteLine("1. Go to game and navigate to 'Create Game'");
            Console.WriteLine("2. When ready, press SPACE in this window");
            Console.WriteLine("3. Then immediately click 'Create' in game");
            Console.WriteLine("4. The patcher will modify MaxPlayers to 5");
            Console.WriteLine();
            Console.WriteLine("Press SPACE when you're ready to create a room...");

            // Wait for user signal
            while (Console.ReadKey(true).Key != ConsoleKey.Spacebar)
            {
                Thread.Sleep(100);
            }

            Console.WriteLine();
            Console.WriteLine("[*] SCANNING AND PATCHING NOW!");
            Console.WriteLine("Creating room in game NOW!");
            Console.WriteLine();

            // Brute force scan and patch
            int patchedCount = BruteForceScanAndPatch();

            Console.WriteLine();
            Console.WriteLine($"[OK] Patched {patchedCount} memory locations!");
            Console.WriteLine();
            Console.WriteLine("Try to have 5 players join the room.");
            Console.WriteLine();
            Console.WriteLine("If it doesn't work, press SPACE and try again.");
            Console.WriteLine("Press Ctrl+C to exit.");
            Console.WriteLine();

            // Keep monitoring
            while (true)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Spacebar)
                {
                    Console.WriteLine("[*] Rescanning and patching...");
                    int count = BruteForceScanAndPatch();
                    Console.WriteLine($"[OK] Patched {count} locations.");
                }

                if (gameProcess.HasExited)
                {
                    Console.WriteLine("[INFO] Game exited.");
                    break;
                }

                Thread.Sleep(100);
            }

            CloseHandle(processHandle);
        }

        static int BruteForceScanAndPatch()
        {
            int patchedCount = 0;
            IntPtr address = IntPtr.Zero;
            MEMORY_BASIC_INFORMATION mbi;

            Console.WriteLine("Scanning memory regions...");

            try
            {
                while (VirtualQueryEx(processHandle, address, out mbi, (uint)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION))) != 0)
                {
                    try
                    {
                        // Only scan committed, readable memory
                        if (mbi.State == MEM_COMMIT &&
                            (mbi.Protect == PAGE_READWRITE || mbi.Protect == PAGE_READONLY) &&
                            mbi.RegionSize.ToInt64() > 0 && mbi.RegionSize.ToInt64() < 100000000) // Max 100MB per region
                        {
                            // Limit buffer size to prevent crashes
                            int bufferSize = Math.Min(mbi.RegionSize.ToInt32(), 10000000); // Max 10MB
                            byte[] buffer = new byte[bufferSize];
                            int bytesRead;

                            if (ReadProcessMemory(processHandle, mbi.BaseAddress, buffer, buffer.Length, out bytesRead))
                            {
                                // Find all bytes with value 4
                                for (int i = 0; i < bytesRead; i++)
                                {
                                    if (buffer[i] == 4)
                                    {
                                        IntPtr targetAddress = mbi.BaseAddress + i;

                                        try
                                        {
                                            // Try to change it to 5
                                            uint oldProtect;
                                            if (VirtualProtectEx(processHandle, targetAddress, (UIntPtr)1, PAGE_EXECUTE_READWRITE, out oldProtect))
                                            {
                                                byte[] newValue = new byte[] { 5 };
                                                int bytesWritten;
                                                if (WriteProcessMemory(processHandle, targetAddress, newValue, 1, out bytesWritten))
                                                {
                                                    patchedCount++;
                                                }
                                                VirtualProtectEx(processHandle, targetAddress, (UIntPtr)1, oldProtect, out _);
                                            }
                                        }
                                        catch { }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Skip this region on error
                        Console.WriteLine($"[WARN] Skipped region at 0x{mbi.BaseAddress.ToInt64():X}: {ex.Message}");
                    }

                    // Move to next region
                    long nextAddress = mbi.BaseAddress.ToInt64() + mbi.RegionSize.ToInt64();

                    // Safety check to avoid infinite loop or overflow
                    if (nextAddress <= 0 || nextAddress >= 0x7FFFFFFFFFFF)
                        break;

                    address = new IntPtr(nextAddress);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Scan error: {ex.Message}");
            }

            return patchedCount;
        }
    }
}
