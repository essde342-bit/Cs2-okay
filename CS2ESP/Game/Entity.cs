using System;
using System.Numerics;
using CS2ESP.Memory;
using CS2ESP.Offsets;

namespace CS2ESP.Game
{
    public struct Matrix4x4
    {
        public float M11, M12, M13, M14;
        public float M21, M22, M23, M24;
        public float M31, M32, M33, M34;
        public float M41, M42, M43, M44;
    }

    public class Entity
    {
        private readonly ProcessMemory _memory;
        public IntPtr Address { get; }

        public Entity(ProcessMemory memory, IntPtr address)
        {
            _memory = memory;
            Address = address;
        }

        public int Health => _memory.Read<int>(IntPtr.Add(Address, OffsetManager.m_iHealth));
        public int TeamNum => _memory.Read<int>(IntPtr.Add(Address, OffsetManager.m_iTeamNum));
        public int LifeState => _memory.Read<int>(IntPtr.Add(Address, OffsetManager.m_lifeState));

        public Vector3 Position
        {
            get
            {
                IntPtr gameSceneNode = _memory.ReadPointer(IntPtr.Add(Address, OffsetManager.m_pGameSceneNode));
                if (gameSceneNode == IntPtr.Zero) return Vector3.Zero;
                return _memory.Read<Vector3>(IntPtr.Add(gameSceneNode, OffsetManager.m_vecAbsOrigin));
            }
        }

        public bool IsAlive => LifeState == 0 && Health > 0 && Health <= 100;

        public bool WorldToScreen(Vector3 worldPos, out Vector2 screenPos, Matrix4x4 viewMatrix, int screenWidth, int screenHeight)
        {
            float w = worldPos.X * viewMatrix.M41 + worldPos.Y * viewMatrix.M42 + worldPos.Z * viewMatrix.M43 + viewMatrix.M44;
            if (w < 0.01f) { screenPos = Vector2.Zero; return false; }

            float x = worldPos.X * viewMatrix.M11 + worldPos.Y * viewMatrix.M12 + worldPos.Z * viewMatrix.M13 + viewMatrix.M14;
            float y = worldPos.X * viewMatrix.M21 + worldPos.Y * viewMatrix.M22 + worldPos.Z * viewMatrix.M23 + viewMatrix.M24;

            float invW = 1.0f / w;
            x *= invW;
            y *= invW;

            screenPos = new Vector2(
                (screenWidth / 2.0f) + (x * screenWidth / 2.0f),
                (screenHeight / 2.0f) - (y * screenHeight / 2.0f)
            );
            return true;
        }
    }
}
