using System;
using CS2ESP.Memory;

namespace CS2ESP.Game
{
    public class Player : Entity
    {
        public Player(ProcessMemory memory, IntPtr address) : base(memory, address) { }

        public string Name
        {
            get
            {
                // Placeholder; player-name lookup is not implemented yet.
                return "Player";
            }
        }

        public bool IsValid => Address != IntPtr.Zero && IsAlive;
    }
}
