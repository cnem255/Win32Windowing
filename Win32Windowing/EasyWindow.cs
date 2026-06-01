using System;
using System.Runtime.InteropServices;

namespace Win32Windowing
{
    public class EasyWindow
    {
        // Events you can subscribe to
        public event Action? OnClose;
        public event Action<int>? OnKeyDown;
        public event Action<int>? OnKeyUp;
        public event Action<int, int>? OnMouseMove;
        public event Action<int, int>? OnMouseClick;

        // Renderer hooks
        public Action<IntPtr>? SetupRenderer;   // called once with window handle
        public Action? RenderFrame;             // called every frame

        // Internal fields
        private IntPtr _hwnd;
        private WndProc? _wndProc;

        // --- Win32 plumbing (hidden from user) ---
        private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct WNDCLASS
        {
            public uint style;
            public WndProc lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            [MarshalAs(UnmanagedType.LPWStr)] public string? lpszMenuName;
            [MarshalAs(UnmanagedType.LPWStr)] public string lpszClassName;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public int pt_x;
            public int pt_y;
        }

        // P/Invoke declarations
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern ushort RegisterClassW(ref WNDCLASS lpWndClass);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateWindowExW(int dwExStyle, string lpClassName, string lpWindowName,
            uint dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] static extern bool UpdateWindow(IntPtr hWnd);
        [DllImport("user32.dll")] static extern sbyte GetMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max);
        [DllImport("user32.dll")] static extern bool TranslateMessage(ref MSG lpMsg);
        [DllImport("user32.dll")] static extern IntPtr DispatchMessage(ref MSG lpMsg);
        [DllImport("user32.dll")] static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] static extern void PostQuitMessage(int code);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string? lpModuleName);

        // Constants
        const int CW_USEDEFAULT = unchecked((int)0x80000000);
        const uint WS_OVERLAPPEDWINDOW = 0x00CF0000;
        const int SW_SHOW = 5;

        // Messages
        const uint WM_DESTROY = 0x0002;
        const uint WM_CLOSE = 0x0010;
        const uint WM_KEYDOWN = 0x0100;
        const uint WM_KEYUP = 0x0101;
        const uint WM_MOUSEMOVE = 0x0200;
        const uint WM_LBUTTONDOWN = 0x0201;

        // --- Public API ---
        public void Create(string title = "My Window", int width = 800, int height = 600)
        {
            _wndProc = WndProcImpl;

            var wc = new WNDCLASS
            {
                lpfnWndProc = _wndProc,
                hInstance = GetModuleHandle(null),
                lpszClassName = "EasyWindowClass"
            };

            RegisterClassW(ref wc);

            _hwnd = CreateWindowExW(
                0, wc.lpszClassName, title,
                WS_OVERLAPPEDWINDOW,
                CW_USEDEFAULT, CW_USEDEFAULT, width, height,
                IntPtr.Zero, IntPtr.Zero, wc.hInstance, IntPtr.Zero);

            ShowWindow(_hwnd, SW_SHOW);
            UpdateWindow(_hwnd);

            SetupRenderer?.Invoke(_hwnd); // let user attach graphics API
        }

        public void RunLoop()
        {
            MSG msg;
            while (true)
            {
                while (GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
                {
                    TranslateMessage(ref msg);
                    DispatchMessage(ref msg);
                }

                RenderFrame?.Invoke(); // user’s simulation + drawing
            }
        }

        // --- Internal WndProc ---
        private IntPtr WndProcImpl(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case WM_CLOSE:
                case WM_DESTROY:
                    OnClose?.Invoke();
                    PostQuitMessage(0);
                    break;
                case WM_KEYDOWN:
                    OnKeyDown?.Invoke((int)wParam);
                    break;
                case WM_KEYUP:
                    OnKeyUp?.Invoke((int)wParam);
                    break;
                case WM_MOUSEMOVE:
                    OnMouseMove?.Invoke((short)(lParam.ToInt32() & 0xFFFF), (short)(lParam.ToInt32() >> 16));
                    break;
                case WM_LBUTTONDOWN:
                    OnMouseClick?.Invoke((short)(lParam.ToInt32() & 0xFFFF), (short)(lParam.ToInt32() >> 16));
                    break;
            }
            return DefWindowProc(hWnd, msg, wParam, lParam);
        }
    }
}