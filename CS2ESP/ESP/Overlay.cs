using System;
using Vector2 = System.Numerics.Vector2;
using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;

namespace CS2ESP.ESP
{
    public class Overlay : IDisposable
    {
        private Device _device;
        private SwapChain _swapChain;
        private DeviceContext _context;
        private RenderTargetView _renderTarget;

        public int Width { get; private set; }
        public int Height { get; private set; }

        public void Initialize(int width, int height)
        {
            Width = width;
            Height = height;

            var desc = new SwapChainDescription
            {
                BufferCount = 1,
                ModeDescription = new ModeDescription(width, height, new Rational(60, 1), Format.R8G8B8A8_UNorm),
                Usage = Usage.RenderTargetOutput,
                OutputHandle = IntPtr.Zero, // TODO: create a transparent topmost Win32 window
                SampleDescription = new SampleDescription(1, 0),
                IsWindowed = true,
                SwapEffect = SwapEffect.Discard
            };

            Device.CreateWithSwapChain(
                SharpDX.Direct3D.DriverType.Hardware,
                DeviceCreationFlags.None,
                desc,
                out _device,
                out _swapChain);

            _context = _device.ImmediateContext;
            var backBuffer = _swapChain.GetBackBuffer<Texture2D>(0);
            _renderTarget = new RenderTargetView(_device, backBuffer);
            backBuffer.Dispose();
        }

        public void BeginFrame()
        {
            _context.OutputMerger.SetRenderTargets(_renderTarget);
            _context.ClearRenderTargetView(_renderTarget, new RawColor4(0, 0, 0, 0));
        }

        public void DrawBox(Vector2 headPos, float height, Color color)
        {
            // Rendering geometry is intentionally left as a placeholder.
        }

        public void EndFrame()
        {
            _swapChain.Present(1, PresentFlags.None);
        }

        public void Dispose()
        {
            _renderTarget?.Dispose();
            _context?.Dispose();
            _swapChain?.Dispose();
            _device?.Dispose();
        }
    }
}
