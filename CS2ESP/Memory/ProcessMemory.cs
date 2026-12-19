using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace CS2ESP.Memory
{
    public class ProcessMemory : IDisposable
    {
        private IntPtr _handle;
        private Process _process;

        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(IntPtr handle, IntPtr address, byte[] buffer, int size, out int read);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr handle);

        private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;

        public IntPtr ClientDllBase { get; private set; }
        public IntPtr EngineDllBase { get; private set; }
        public int ClientDllSize { get; private set; }
        public int EngineDllSize { get; private set; }

        public bool Attach()
        {
            var processes = Process.GetProcessesByName("cs2");
            if (processes.Length == 0) return false;

            _process = processes[0];
            _handle = OpenProcess(PROCESS_ALL_ACCESS, false, _process.Id);
            if (_handle == IntPtr.Zero) return false;

            foreach (ProcessModule module in _process.Modules)
            {
                if (module.ModuleName.Equals("client.dll", StringComparison.OrdinalIgnoreCase))
                {
                    ClientDllBase = module.BaseAddress;
                    ClientDllSize = module.ModuleMemorySize;
                }
                else if (module.ModuleName.Equals("engine2.dll", StringComparison.OrdinalIgnoreCase))
                {
                    EngineDllBase = module.BaseAddress;
                    EngineDllSize = module.ModuleMemorySize;
                }
            }

            return ClientDllBase != IntPtr.Zero && EngineDllBase != IntPtr.Zero;
        }

        public T Read<T>(IntPtr address) where T : struct
        {
            int size = Marshal.SizeOf<T>();
            byte[] buffer = new byte[size];
            ReadProcessMemory(_handle, address, buffer, size, out _);

            GCHandle gcHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            try
            {
                return Marshal.PtrToStructure<T>(gcHandle.AddrOfPinnedObject());
            }
            finally
            {
                gcHandle.Free();
            }
        }

        public byte[] ReadBytes(IntPtr address, int size)
        {
            byte[] buffer = new byte[size];
            ReadProcessMemory(_handle, address, buffer, size, out _);
            return buffer;
        }

        public IntPtr ReadPointer(IntPtr address)
        {
            return Read<IntPtr>(address);
        }

        public void Dispose()
        {
            if (_handle != IntPtr.Zero)
            {
                CloseHandle(_handle);
                _handle = IntPtr.Zero;
            }

            _process?.Dispose();
        }
    }
}
