using System;
using System.Threading;
using CS2ESP.Memory;
using CS2ESP.Offsets;
using CS2ESP.Game;

namespace CS2ESP
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("[*] CS2 External ESP Base");
            Console.WriteLine("[*] Waiting for CS2 process...");

            using var memory = new ProcessMemory();
            while (!memory.Attach())
            {
                Thread.Sleep(1000);
            }
            Console.WriteLine("[+] Attached to CS2");

            var scanner = new PatternScanner(memory);
            OffsetManager.Resolve(memory, scanner);

            Console.WriteLine("[*] ESP loop starting... Press Ctrl+C to exit.");

            while (true)
            {
                try
                {
                    var viewMatrix = memory.Read<Matrix4x4>(
                        IntPtr.Add(memory.ClientDllBase, OffsetManager.dwViewMatrix.ToInt64()));

                    IntPtr entityListPtr = memory.ReadPointer(
                        IntPtr.Add(memory.ClientDllBase, OffsetManager.dwEntityList.ToInt64()));

                    if (entityListPtr != IntPtr.Zero)
                    {
                        // Entity iteration is not implemented in this starter project.
                    }

                    _ = viewMatrix;
                    Thread.Sleep(1);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] Error: {ex.Message}");
                    Thread.Sleep(100);
                }
            }
        }
    }
}
