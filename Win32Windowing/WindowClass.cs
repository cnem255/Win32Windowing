using System;
using System.Runtime.InteropServices;

namespace Win32Windowing
{
    public sealed class WindowClass : IDisposable
    {
        public string ClassName { get; }
        private readonly IntPtr _hInstance;
        private readonly WndProcDelegate _wndProc;
        private bool _registered;

        public WindowClass(string className, WndProcDelegate wndProc, uint style = 0)
        {
            ClassName = className ?? throw new ArgumentNullException(nameof(className));
            _hInstance = Win32.GetModuleHandleW(null);
            _wndProc = wndProc ?? throw new ArgumentNullException(nameof(wndProc));

            var wc = new Win32.WNDCLASSEXW
            {
                cbSize = (uint)Marshal.SizeOf<Win32.WNDCLASSEXW>(),
                style = style,
                lpfnWndProc = _wndProc,
                cbClsExtra = 0,
                cbWndExtra = 0,
                hInstance = _hInstance,
                hIcon = IntPtr.Zero,
                hCursor = Win32.LoadCursorW(IntPtr.Zero, Win32.IDC_ARROW),
                hbrBackground = Win32.COLOR_WINDOW,
                lpszMenuName = null,
                lpszClassName = ClassName,
                hIconSm = IntPtr.Zero
            };

            var atom = Win32.RegisterClassExW(ref wc);
            if (atom == 0)
            {
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "RegisterClassExW failed");
            }
            _registered = true;
        }

        public void Dispose()
        {
            if (_registered)
            {
                Win32.UnregisterClassW(ClassName, _hInstance);
                _registered = false;
            }
        }
    }
}
