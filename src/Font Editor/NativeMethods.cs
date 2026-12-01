using System;
using System.Runtime.InteropServices;

namespace FontEditor
{
    internal static class NativeMethods
    {
        public static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        public const int WM_SETREDRAW = 11;
        
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
