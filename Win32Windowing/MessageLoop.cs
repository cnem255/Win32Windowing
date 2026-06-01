using System;

namespace Win32Windowing
{
    public static class MessageLoop
    {
        public static int Run()
        {
            while (true)
            {
                if (Win32.GetMessageW(out var msg, IntPtr.Zero, 0, 0) <= 0)
                    break;

                Win32.TranslateMessage(ref msg);
                Win32.DispatchMessageW(ref msg);
            }
            return 0;
        }

        // Pump a single frame (for modeless loop or integrating with render/update loops)
        public static bool PumpOnce()
        {
            // PeekMessage could be added for true non-blocking loops; for simplicity, use GetMessage with zero window range
            // This example keeps it blocking for clarity. For modeless, replace with PeekMessage.
            return Win32.GetMessageW(out var msg, IntPtr.Zero, 0, 0) > 0
                && (Win32.TranslateMessage(ref msg) | (Win32.DispatchMessageW(ref msg) != IntPtr.Zero)) == true;
        }
    }
}
