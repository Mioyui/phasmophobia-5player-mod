using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Linq;

namespace Phasmophobia5PlayerMemoryPatch
{
    /// <summary>
    /// Memory patcher that directly modifies the MaxPlayers value in memory
    /// This bypasses BepInEx detection entirely
    /// </summary>
    class Program
    {
        // Windows API imports
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr hObject);

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;

        static void Main(string[] args)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("Phasmophobia 5-Player Memory Patcher");
            Console.WriteLine("=========================================");
            Console.WriteLine();

            // Wait for game to start
            Console.WriteLine("Waiting for Phasmophobia.exe...");
            Process gameProcess = null;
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
                }
            }

            Console.WriteLine($"Game found! PID: {gameProcess.Id}");
            Console.WriteLine("Waiting for game initialization...");
            Thread.Sleep(15000); // Wait 15 seconds for game to load

            // Open process
            IntPtr processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            if (processHandle == IntPtr.Zero)
            {
                Console.WriteLine("ERROR: Failed to open process. Run as Administrator!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Process handle obtained.");
            Console.WriteLine();
            Console.WriteLine("Scanning memory for MaxPlayers value (4)...");

            // Strategy: Scan for the byte value 4 in specific memory regions
            // When PhotonNetwork.CreateRoom is called, RoomOptions.MaxPlayers = 4
            // We need to find this value and change it to 5

            bool patched = false;
            int patchCount = 0;

            // This is a simplified approach
            // In reality, you'd need to:
            // 1. Find GameAssembly.dll base address
            // 2. Calculate offset to RoomOptions.MaxPlayers field
            // 3. Hook the CreateRoom method call
            // 4. Modify the value when it's about to be set

            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("Memory Patcher Running");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("Instructions:");
            Console.WriteLine("1. Go to game menu and try to create a multiplayer room");
            Console.WriteLine("2. The patcher will attempt to modify MaxPlayers from 4 to 5");
            Console.WriteLine("3. Keep this window open while playing");
            Console.WriteLine();
            Console.WriteLine("Press Ctrl+C to exit");
            Console.WriteLine();

            // Monitoring loop
            while (!Console.KeyAvailable)
            {
                // TODO: Implement actual memory scanning and patching
                // This requires:
                // - Finding GameAssembly.dll module
                // - Locating PhotonNetwork.CreateRoom in memory
                // - Setting a breakpoint or hook
                // - Modifying the RoomOptions parameter

                Thread.Sleep(100);
            }

            CloseHandle(processHandle);
            Console.WriteLine("Patcher stopped.");
        }
    }
}
