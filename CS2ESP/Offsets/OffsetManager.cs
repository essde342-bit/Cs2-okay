using System;
using CS2ESP.Memory;

namespace CS2ESP.Offsets
{
    // Offset constants supplied with the project template; verify against the exact game build.
    // Failed signature scans retain the fallback values.
    public static class OffsetManager
    {
        // client.dll global offsets
        public static IntPtr dwEntityList = (IntPtr)0x27145B0;
        public static IntPtr dwLocalPlayerPawn = (IntPtr)0x255EAB8;
        public static IntPtr dwViewMatrix = (IntPtr)0x25643D0;
        public static IntPtr dwLocalPlayerController = (IntPtr)0x2536300;
        public static IntPtr dwGameRules = (IntPtr)0x1BB4648;

        // C_BaseEntity field offsets
        public const int m_iHealth = 0x34C;
        public const int m_iTeamNum = 0x3E7;
        public const int m_pGameSceneNode = 0x330;
        public const int m_lifeState = 0x354;
        public const int m_fFlags = 0x3F4;

        // CGameSceneNode -> position
        public const int m_vecAbsOrigin = 0xD0;

        // CCSPlayerController
        public const int m_hPlayerPawn = 0x7FC;
        public const int m_iszPlayerName = 0x660;

        // Signature patterns used by the scanner
        public const string sig_EntityList = "48 8B 0D ?? ?? ?? ?? 48 89 7C 24 ?? 8B FA";
        public const string sig_LocalPlayerPawn = "48 8B 05 ?? ?? ?? ?? 48 85 C0 74 ?? F3 0F 10 80";
        public const string sig_ViewMatrix = "48 8D 0D ?? ?? ?? ?? 48 C1 E0 06";

        public static void Resolve(ProcessMemory memory, PatternScanner scanner)
        {
            Console.WriteLine("[*] Resolving offsets via pattern scan...");

            var entityListResult = scanner.ScanWithOffset(
                sig_EntityList, 3, 4, memory.ClientDllBase, memory.ClientDllSize);
            if (entityListResult != IntPtr.Zero)
            {
                dwEntityList = entityListResult;
                Console.WriteLine($"[+] dwEntityList resolved: 0x{entityListResult.ToInt64():X}");
            }
            else
            {
                Console.WriteLine($"[!] EntityList pattern failed, using fallback: 0x{dwEntityList.ToInt64():X}");
            }

            var localPawnResult = scanner.ScanWithOffset(
                sig_LocalPlayerPawn, 3, 4, memory.ClientDllBase, memory.ClientDllSize);
            if (localPawnResult != IntPtr.Zero)
            {
                dwLocalPlayerPawn = localPawnResult;
                Console.WriteLine($"[+] dwLocalPlayerPawn resolved: 0x{localPawnResult.ToInt64():X}");
            }
            else
            {
                Console.WriteLine($"[!] LocalPlayerPawn pattern failed, using fallback: 0x{dwLocalPlayerPawn.ToInt64():X}");
            }

            var viewMatrixResult = scanner.ScanWithOffset(
                sig_ViewMatrix, 3, 4, memory.ClientDllBase, memory.ClientDllSize);
            if (viewMatrixResult != IntPtr.Zero)
            {
                dwViewMatrix = viewMatrixResult;
                Console.WriteLine($"[+] dwViewMatrix resolved: 0x{viewMatrixResult.ToInt64():X}");
            }
            else
            {
                Console.WriteLine($"[!] ViewMatrix pattern failed, using fallback: 0x{dwViewMatrix.ToInt64():X}");
            }

            Console.WriteLine("[*] Offset resolution complete.");
        }
    }
}
