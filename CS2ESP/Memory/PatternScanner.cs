using System;
using System.Collections.Generic;

namespace CS2ESP.Memory
{
    public class PatternScanner
    {
        private readonly ProcessMemory _memory;

        public PatternScanner(ProcessMemory memory)
        {
            _memory = memory;
        }

        public IntPtr Scan(string pattern, IntPtr baseAddress, int size)
        {
            byte[] bytes = ParsePattern(pattern);
            byte[] moduleBytes = _memory.ReadBytes(baseAddress, size);

            for (int i = 0; i <= moduleBytes.Length - bytes.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < bytes.Length; j++)
                {
                    if (bytes[j] != 0xCC && moduleBytes[i + j] != bytes[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found) return IntPtr.Add(baseAddress, i);
            }
            return IntPtr.Zero;
        }

        public IntPtr ScanWithOffset(string pattern, int instructionOffset, int ripOffset, IntPtr baseAddress, int size)
        {
            IntPtr match = Scan(pattern, baseAddress, size);
            if (match == IntPtr.Zero) return IntPtr.Zero;

            IntPtr instrAddr = IntPtr.Add(match, instructionOffset);
            int relOffset = _memory.Read<int>(instrAddr);
            return IntPtr.Add(instrAddr, ripOffset + relOffset);
        }

        private byte[] ParsePattern(string pattern)
        {
            var tokens = pattern.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var bytes = new List<byte>();
            foreach (var token in tokens)
            {
                if (token == "?" || token == "??")
                    bytes.Add(0xCC);
                else
                    bytes.Add(Convert.ToByte(token, 16));
            }
            return bytes.ToArray();
        }
    }
}
