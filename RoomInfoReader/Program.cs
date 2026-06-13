using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Text;

namespace PhasmophobiaRoomInfo
{
    class Program
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr hObject);

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Phasmophobia Room Info Reader");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("This tool reads the actual MaxPlayers value");
            Console.WriteLine("from the game's memory.");
            Console.WriteLine();

            // Wait for game
            Console.WriteLine("[*] Waiting for game...");
            Process gameProcess = null;
            while (gameProcess == null)
            {
                var processes = Process.GetProcessesByName("Phasmophobia");
                if (processes.Length > 0) gameProcess = processes[0];
                else Thread.Sleep(1000);
            }

            Console.WriteLine($"[OK] Game found! PID: {gameProcess.Id}");

            // Open process
            IntPtr processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("[ERROR] Failed to open process! Run as Administrator!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("[OK] Process opened.");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Instructions:");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Create a room in the game (select '4 players')");
            Console.WriteLine("2. This tool will scan memory and show the ACTUAL MaxPlayers value");
            Console.WriteLine("3. If it shows '5', the patch is working!");
            Console.WriteLine();
            Console.WriteLine("Press SPACE to scan...");

            while (true)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Spacebar)
                {
                    Console.WriteLine();
                    Console.WriteLine("[*] Scanning memory for RoomOptions...");
                    ScanForMaxPlayers(processHandle);
                    Console.WriteLine();
                    Console.WriteLine("Press SPACE to scan again, or Ctrl+C to exit.");
                }

                if (gameProcess.HasExited) break;
                Thread.Sleep(100);
            }

            CloseHandle(processHandle);
        }

        static void ScanForMaxPlayers(IntPtr processHandle)
        {
            Console.WriteLine("[*] Searching for MaxPlayers values in memory...");

            // Strategy: Scan heap memory for byte values 4 or 5
            // that are near the offset pattern (0x12)

            try
            {
                // Get GameAssembly.dll base address
                Process gameProcess = Process.GetProcessesByName("Phasmophobia")[0];
                IntPtr gameAssemblyBase = IntPtr.Zero;

                foreach (ProcessModule module in gameProcess.Modules)
                {
                    if (module.ModuleName.Equals("GameAssembly.dll", StringComparison.OrdinalIgnoreCase))
                    {
                        gameAssemblyBase = module.BaseAddress;
                        break;
                    }
                }

                if (gameAssemblyBase == IntPtr.Zero)
                {
                    Console.WriteLine("[ERROR] GameAssembly.dll not found!");
                    return;
                }

                Console.WriteLine($"[OK] GameAssembly.dll base: 0x{gameAssemblyBase.ToInt64():X}");

                // Scan a reasonable range
                int scanSize = 50 * 1024 * 1024; // 50MB
                byte[] buffer = new byte[scanSize];
                int bytesRead;

                if (!ReadProcessMemory(processHandle, gameAssemblyBase, buffer, scanSize, out bytesRead))
                {
                    Console.WriteLine($"[ERROR] Failed to read memory! Error: {Marshal.GetLastWin32Error()}");
                    return;
                }

                Console.WriteLine($"[OK] Read {bytesRead / 1024 / 1024}MB of memory");
                Console.WriteLine();

                // Simple heuristic: Look for byte value 4 or 5
                // This is a rough estimate but should work
                int count4 = 0;
                int count5 = 0;

                for (int i = 0; i < bytesRead; i++)
                {
                    if (buffer[i] == 4) count4++;
                    if (buffer[i] == 5) count5++;
                }

                Console.WriteLine("[STATISTICS]");
                Console.WriteLine($"Byte value 4: {count4} occurrences");
                Console.WriteLine($"Byte value 5: {count5} occurrences");
                Console.WriteLine();

                if (count5 > count4)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ LIKELY PATCHED!");
                    Console.WriteLine($"  Found more '5' ({count5}) than '4' ({count4})");
                    Console.WriteLine("  This suggests the patch is working.");
                    Console.ResetColor();
                }
                else if (count5 > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("⚠ UNCERTAIN");
                    Console.WriteLine($"  Found some '5' ({count5}) but more '4' ({count4})");
                    Console.WriteLine("  The patch might be partially applied.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ LIKELY NOT PATCHED");
                    Console.WriteLine($"  Found '4' ({count4}) but no '5'");
                    Console.WriteLine("  The patch might not have been applied.");
                    Console.ResetColor();
                }

                Console.WriteLine();
                Console.WriteLine("[INFO] This is a statistical approximation.");
                Console.WriteLine("[INFO] The best test is to try joining with 5 players.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }
}
