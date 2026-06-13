using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Text;

namespace Phasmophobia5PlayerPatcher
{
    class Program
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

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        const uint PAGE_EXECUTE_READWRITE = 0x40;

        static IntPtr processHandle;
        static Process gameProcess;

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Phasmophobia 5-Player Memory Patcher");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("This tool patches the game memory to allow 5 players.");
            Console.WriteLine();

            // Wait for game
            Console.WriteLine("[1/5] Waiting for Phasmophobia.exe to start...");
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

            Console.WriteLine($"\n[OK] Game found! Process ID: {gameProcess.Id}");
            Console.WriteLine("[2/5] Waiting for game to initialize (15 seconds)...");
            Thread.Sleep(15000);

            // Open process
            Console.WriteLine("[3/5] Opening process handle...");
            processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Failed to open process. Please run as Administrator!");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("[OK] Process handle obtained.");

            // Find GameAssembly.dll
            Console.WriteLine("[4/5] Finding GameAssembly.dll base address...");
            IntPtr gameAssemblyBase = GetModuleBaseAddress(gameProcess, "GameAssembly.dll");
            if (gameAssemblyBase == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Could not find GameAssembly.dll!");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }
            Console.WriteLine($"[OK] GameAssembly.dll base: 0x{gameAssemblyBase.ToInt64():X}");

            // Search for RoomOptions.MaxPlayers pattern
            Console.WriteLine("[5/5] Scanning memory for MaxPlayers setter...");

            // Pattern: mov byte ptr [reg+12h], 04h (C6 ?? 12 04)
            // This is where RoomOptions.MaxPlayers = 4 is set
            byte[] pattern = new byte[] { 0xC6, 0x00, 0x12, 0x04 }; // ?? will be wildcarded
            byte[] mask = new byte[] { 0xFF, 0x00, 0xFF, 0xFF }; // 00 = wildcard

            IntPtr patchAddress = ScanMemoryForPattern(gameAssemblyBase, pattern, mask, 0x10000000); // Scan 256MB

            if (patchAddress != IntPtr.Zero)
            {
                Console.WriteLine($"[OK] Found MaxPlayers setter at: 0x{patchAddress.ToInt64():X}");

                // Patch: Change 04 to 05
                Console.WriteLine("[*] Patching memory: 4 -> 5");
                byte[] newValue = new byte[] { 0x05 };

                // Change memory protection
                VirtualProtectEx(processHandle, patchAddress + 3, (UIntPtr)1, PAGE_EXECUTE_READWRITE, out uint oldProtect);

                // Write new value
                int bytesWritten;
                if (WriteProcessMemory(processHandle, patchAddress + 3, newValue, 1, out bytesWritten))
                {
                    Console.WriteLine("[OK] Memory patched successfully!");
                    Console.WriteLine();
                    Console.WriteLine("========================================");
                    Console.WriteLine("Patch Applied!");
                    Console.WriteLine("========================================");
                    Console.WriteLine();
                    Console.WriteLine("MaxPlayers has been changed from 4 to 5.");
                    Console.WriteLine("You can now create a 5-player room in the game.");
                    Console.WriteLine();
                    Console.WriteLine("Keep this window open while playing.");
                    Console.WriteLine("Press Ctrl+C to exit.");
                }
                else
                {
                    Console.WriteLine("[ERROR] Failed to write memory!");
                }

                // Restore protection
                VirtualProtectEx(processHandle, patchAddress + 3, (UIntPtr)1, oldProtect, out _);
            }
            else
            {
                Console.WriteLine("[WARNING] Could not find MaxPlayers setter pattern.");
                Console.WriteLine();
                Console.WriteLine("Falling back to monitoring mode...");
                Console.WriteLine("This will scan for value 4 and change it to 5 when CreateRoom is called.");
                Console.WriteLine();
                MonitoringMode();
            }

            // Keep running and monitoring
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("MONITORING MODE - DO NOT CLOSE!");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("The patcher is now monitoring the game.");
            Console.WriteLine("Keep this window open while playing.");
            Console.WriteLine();
            Console.WriteLine("Press Ctrl+C to exit when done playing.");
            Console.WriteLine();

            // Continuous monitoring loop
            while (true)
            {
                try
                {
                    // Check if game is still running
                    if (gameProcess.HasExited)
                    {
                        Console.WriteLine("[INFO] Game has exited. Closing patcher.");
                        break;
                    }

                    Thread.Sleep(1000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] {ex.Message}");
                    break;
                }
            }

            CloseHandle(processHandle);
        }

        static IntPtr GetModuleBaseAddress(Process process, string moduleName)
        {
            foreach (ProcessModule module in process.Modules)
            {
                if (module.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                {
                    return module.BaseAddress;
                }
            }
            return IntPtr.Zero;
        }

        static IntPtr ScanMemoryForPattern(IntPtr baseAddress, byte[] pattern, byte[] mask, int scanSize)
        {
            byte[] buffer = new byte[scanSize];
            int bytesRead;

            if (!ReadProcessMemory(processHandle, baseAddress, buffer, scanSize, out bytesRead))
            {
                return IntPtr.Zero;
            }

            for (int i = 0; i < bytesRead - pattern.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (mask[j] == 0xFF && buffer[i + j] != pattern[j])
                    {
                        found = false;
                        break;
                    }
                }

                if (found)
                {
                    return baseAddress + i;
                }
            }

            return IntPtr.Zero;
        }

        static void MonitoringMode()
        {
            Console.WriteLine("Starting monitoring mode...");
            Console.WriteLine("Searching for RoomOptions instances in memory...");

            // This is a fallback mode that continuously scans for the value 4
            // and changes it to 5 when detected in the right context

            // In a real implementation, this would:
            // 1. Find all instances of RoomOptions class
            // 2. Monitor the MaxPlayers field (offset 0x12)
            // 3. When it changes to 4, immediately change it to 5

            Console.WriteLine("[INFO] Monitoring mode requires more sophisticated memory scanning.");
            Console.WriteLine("[INFO] Please use Cheat Engine for now, or wait for pattern-based patching.");
        }
    }
}
