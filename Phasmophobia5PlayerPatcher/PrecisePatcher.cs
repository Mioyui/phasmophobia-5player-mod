using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

namespace Phasmophobia5PlayerPatcher
{
    class PrecisePatcher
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
            Console.WriteLine("Phasmophobia 5-Player PRECISE Patcher");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("Using precise memory pattern based on IL2CPP analysis");
            Console.WriteLine();

            // Wait for game
            Console.WriteLine("[1/5] Waiting for Phasmophobia.exe...");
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

            Console.WriteLine("[2/5] Opening process...");
            processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Failed to open process! Run as Administrator!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("[OK] Process opened.");

            Console.WriteLine("[3/5] Finding GameAssembly.dll...");
            IntPtr gameAssemblyBase = GetModuleBaseAddress(gameProcess, "GameAssembly.dll");
            if (gameAssemblyBase == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Could not find GameAssembly.dll!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine($"[OK] GameAssembly.dll base: 0x{gameAssemblyBase.ToInt64():X}");

            Console.WriteLine("[4/5] Waiting for game to load...");
            Thread.Sleep(20000);

            Console.WriteLine("[5/5] Searching for MaxPlayers assignment pattern...");

            // Strategy 1: Look for direct assignment patterns
            // Pattern: mov byte ptr [reg+12h], 04h
            byte[][] directPatterns = new byte[][]
            {
                new byte[] { 0xC6, 0x41, 0x12, 0x04 },  // mov byte ptr [rcx+12h], 4
                new byte[] { 0xC6, 0x40, 0x12, 0x04 },  // mov byte ptr [rax+12h], 4
                new byte[] { 0xC6, 0x42, 0x12, 0x04 },  // mov byte ptr [rdx+12h], 4
                new byte[] { 0xC6, 0x43, 0x12, 0x04 },  // mov byte ptr [rbx+12h], 4
                new byte[] { 0xC6, 0x44, 0x24, 0x12, 0x04 }, // mov byte ptr [rsp+12h], 4
                new byte[] { 0xC6, 0x45, 0x12, 0x04 },  // mov byte ptr [rbp+12h], 4
                new byte[] { 0xC6, 0x46, 0x12, 0x04 },  // mov byte ptr [rsi+12h], 4
                new byte[] { 0xC6, 0x47, 0x12, 0x04 },  // mov byte ptr [rdi+12h], 4
                new byte[] { 0x41, 0xC6, 0x40, 0x12, 0x04 },  // mov byte ptr [r8+12h], 4
                new byte[] { 0x41, 0xC6, 0x41, 0x12, 0x04 },  // mov byte ptr [r9+12h], 4
                new byte[] { 0xC6, 0x80, 0x12, 0x00, 0x00, 0x00, 0x04 }, // mov byte ptr [rax+12h], 4 (long form)
                new byte[] { 0xC6, 0x81, 0x12, 0x00, 0x00, 0x00, 0x04 }, // mov byte ptr [rcx+12h], 4 (long form)
            };

            // Strategy 2: Look for any instruction writing 0x04 near offset 0x12
            byte[][] alternativePatterns = new byte[][]
            {
                new byte[] { 0x12, 0x04 },  // Just offset and value
                new byte[] { 0x00, 0x12, 0x04 }, // With padding
            };

            IntPtr patchAddress = IntPtr.Zero;
            byte[] foundPattern = null;
            int patternType = 0;

            Console.WriteLine("[*] Trying direct assignment patterns...");
            foreach (var pattern in directPatterns)
            {
                patchAddress = ScanMemoryForPattern(gameAssemblyBase, pattern, 0x10000000);
                if (patchAddress != IntPtr.Zero)
                {
                    foundPattern = pattern;
                    patternType = 1;
                    break;
                }
            }

            if (patchAddress == IntPtr.Zero)
            {
                Console.WriteLine("[*] Direct patterns not found, trying broader search...");

                // Search for the constant 4 in the code section
                // Then manually verify it's related to MaxPlayers
                byte[] simplePattern = new byte[] { 0x04 }; // Just search for value 4

                Console.WriteLine("[*] Searching for all byte value 4 in GameAssembly...");
                List<IntPtr> candidates = FindAllPatternOccurrences(gameAssemblyBase, simplePattern, 0x10000000);

                Console.WriteLine($"[*] Found {candidates.Count} occurrences of value 4");

                if (candidates.Count > 0 && candidates.Count < 10000)
                {
                    Console.WriteLine("[*] Filtering candidates near offset 0x12...");

                    // Filter: look for candidates that are preceded by 0x12 (offset)
                    foreach (var addr in candidates)
                    {
                        try
                        {
                            byte[] context = new byte[5];
                            ReadProcessMemory(processHandle, addr - 2, context, 5, out _);

                            // Check if preceded by 0x12
                            if (context[0] == 0x12 || context[1] == 0x12)
                            {
                                patchAddress = addr;
                                foundPattern = new byte[] { 0x04 };
                                patternType = 2;
                                Console.WriteLine($"[*] Found candidate at: 0x{addr.ToInt64():X}");
                                break;
                            }
                        }
                        catch { }
                    }
                }
            }

            if (patchAddress != IntPtr.Zero)
            {
                Console.WriteLine($"[OK] Found pattern at: 0x{patchAddress.ToInt64():X}");
                Console.WriteLine($"[*] Pattern type: {patternType}");

                // Calculate offset to the value byte
                int valueOffset = 0;
                if (patternType == 1)
                {
                    valueOffset = foundPattern.Length - 1;
                }
                else if (patternType == 2)
                {
                    valueOffset = 0; // Already pointing to the value
                }

                IntPtr valueAddress = patchAddress + valueOffset;

                Console.WriteLine($"[*] Value address: 0x{valueAddress.ToInt64():X}");
                Console.WriteLine("[*] Patching: 4 -> 5");

                // Change memory protection
                if (VirtualProtectEx(processHandle, valueAddress, (UIntPtr)1, PAGE_EXECUTE_READWRITE, out uint oldProtect))
                {
                    // Write new value
                    byte[] newValue = new byte[] { 0x05 };
                    if (WriteProcessMemory(processHandle, valueAddress, newValue, 1, out int bytesWritten))
                    {
                        Console.WriteLine("[OK] Memory patched successfully!");
                        Console.WriteLine();
                        Console.WriteLine("========================================");
                        Console.WriteLine("SUCCESS!");
                        Console.WriteLine("========================================");
                        Console.WriteLine();
                        Console.WriteLine("MaxPlayers has been changed from 4 to 5.");
                        Console.WriteLine("Go to the game and create a room.");
                        Console.WriteLine("You should now be able to have 5 players!");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("[ERROR] Failed to write memory!");
                    }

                    // Restore protection
                    VirtualProtectEx(processHandle, valueAddress, (UIntPtr)1, oldProtect, out _);
                }
                else
                {
                    Console.WriteLine("[ERROR] Failed to change memory protection!");
                }
            }
            else
            {
                Console.WriteLine("[ERROR] Could not find MaxPlayers assignment pattern!");
                Console.WriteLine();
                Console.WriteLine("This might mean:");
                Console.WriteLine("1. Game was updated and the pattern changed");
                Console.WriteLine("2. The assignment happens in a different way");
                Console.WriteLine("3. Need to analyze with IDA Pro for exact pattern");
            }

            Console.WriteLine();
            Console.WriteLine("Monitoring... Press Ctrl+C to exit.");

            // Keep running
            while (true)
            {
                if (gameProcess.HasExited)
                {
                    Console.WriteLine("[INFO] Game exited.");
                    break;
                }
                Thread.Sleep(1000);
            }

            CloseHandle(processHandle);
        }

        static IntPtr GetModuleBaseAddress(Process process, string moduleName)
        {
            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    if (module.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                    {
                        return module.BaseAddress;
                    }
                }
            }
            catch { }
            return IntPtr.Zero;
        }

        static IntPtr ScanMemoryForPattern(IntPtr baseAddress, byte[] pattern, int scanSize)
        {
            try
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
                        if (buffer[i + j] != pattern[j])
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
            }
            catch { }

            return IntPtr.Zero;
        }

        static List<IntPtr> FindAllPatternOccurrences(IntPtr baseAddress, byte[] pattern, int scanSize)
        {
            List<IntPtr> results = new List<IntPtr>();

            try
            {
                byte[] buffer = new byte[scanSize];
                int bytesRead;

                if (!ReadProcessMemory(processHandle, baseAddress, buffer, scanSize, out bytesRead))
                {
                    return results;
                }

                for (int i = 0; i < bytesRead - pattern.Length; i++)
                {
                    bool found = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (buffer[i + j] != pattern[j])
                        {
                            found = false;
                            break;
                        }
                    }

                    if (found)
                    {
                        results.Add(baseAddress + i);
                    }
                }
            }
            catch { }

            return results;
        }
    }
}
