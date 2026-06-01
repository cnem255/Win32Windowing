using System;
using System.Runtime.InteropServices;

namespace Win32Windowing
{
    public class Window
    {
        public IntPtr Handle { get; private set; }
        public string Title { get; }
        public event Action? Created;
        public event Action<int, int, int>? Resized; // width, height, sizeType
        public event Action? Painted;
        public event Action? Closed;
        public event Action<int>? KeyDown; // virtual-key code
        public event Action<int>? KeyUp;
        public event Action<int, int>? MouseMove; // x,y
        public event Action<int, int>? MouseDown;
        public event Action<int, int>? MouseUp;

        private readonly WindowClass _class;
        private readonly uint _style;
        private readonly uint _exStyle;

        // Optional: user-provided message filter for advanced routing
        public Func<IntPtr, uint, IntPtr, IntPtr, IntPtr>? WndProcFilter { get; set; }

        public Window(string className, string title, uint style = Win32.WS_OVERLAPPEDWINDOW | Win32.WS_VISIBLE, uint exStyle = Win32.WS_EX_APPWINDOW)
        {
            Title = title ?? "Window";
            _style = style;
            _exStyle = exStyle;
            _class = new WindowClass(className, InternalWndProc);
        }

        public void Create(int x = Win32.CW_USEDEFAULT, int y = Win32.CW_USEDEFAULT, int width = 800, int height = 600, IntPtr parent = default)
        {
            Handle = Win32.CreateWindowExW(
                _exStyle,
                _class.ClassName,
                Title,
                _style,
                x, y, width, height,
                parent,
                IntPtr.Zero,
                Win32.GetModuleHandleW(null),
                IntPtr.Zero);

            if (Handle == IntPtr.Zero)
            {
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "CreateWindowExW failed");
            }

            Win32.ShowWindow(Handle, Win32.SW_SHOW);
            Win32.UpdateWindow(Handle);
        }

        public void Destroy()
        {
            // Let WM_CLOSE/WM_DESTROY clean up; PostMessage could be used here if needed.
            Closed?.Invoke();
        }

        private IntPtr InternalWndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            // Allow advanced interception
            var filtered = WndProcFilter?.Invoke(hWnd, msg, wParam, lParam);
            if (filtered.HasValue && filtered.Value != IntPtr.Zero)
                return filtered.Value;

            switch (msg)
            {
                case Win32.WM_CREATE:
                    Created?.Invoke();
                    break;

                case Win32.WM_SIZE:
                    {
                        int width = (int)(lParam.ToInt64() & 0xFFFF);
                        int height = (int)((lParam.ToInt64() >> 16) & 0xFFFF);
                        int sizeType = (int)wParam;
                        Resized?.Invoke(width, height, sizeType);
                        break;
                    }

                case Win32.WM_PAINT:
                    {
                        var ps = new Win32.PAINTSTRUCT { rgbReserved = new byte[32] };
                        var hdc = Win32.BeginPaint(hWnd, out ps);
                        // Paint with GDI if desired. For now, we just end paint.
                        Win32.EndPaint(hWnd, ref ps);
                        Painted?.Invoke();
                        return IntPtr.Zero;
                    }

                case Win32.WM_KEYDOWN:
                    KeyDown?.Invoke((int)wParam);
                    break;

                case Win32.WM_KEYUP:
                    KeyUp?.Invoke((int)wParam);
                    break;

                case Win32.WM_MOUSEMOVE:
                    {
                        int x = (short)(lParam.ToInt64() & 0xFFFF);
                        int y = (short)((lParam.ToInt64() >> 16) & 0xFFFF);
                        MouseMove?.Invoke(x, y);
                        break;
                    }

                case Win32.WM_LBUTTONDOWN:
                    {
                        int x = (short)(lParam.ToInt64() & 0xFFFF);
                        int y = (short)((lParam.ToInt64() >> 16) & 0xFFFF);
                        MouseDown?.Invoke(x, y);
                        break;
                    }

                case Win32.WM_LBUTTONUP:
                    {
                        int x = (short)(lParam.ToInt64() & 0xFFFF);
                        int y = (short)((lParam.ToInt64() >> 16) & 0xFFFF);
                        MouseUp?.Invoke(x, y);
                        break;
                    }

                case Win32.WM_CLOSE:
                    Closed?.Invoke();
                    break;

                case Win32.WM_DESTROY:
                    Win32.PostQuitMessage(0);
                    return IntPtr.Zero;
            }

            return Win32.DefWindowProcW(hWnd, msg, wParam, lParam);
        }
    }
}
