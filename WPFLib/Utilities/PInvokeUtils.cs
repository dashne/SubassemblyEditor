using System.Runtime.InteropServices;
using System.Text;

namespace WPFLib.Utilities
{
    public static class PInvokeUtils
    {
        [DllImport("coredll.dll", EntryPoint = "GetModuleHandleW", SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string moduleName);
        [DllImport("kernel32", CharSet = CharSet.Auto)]
        public static extern IntPtr LoadLibrary(string filename);
        [DllImport("kernel32", CharSet = CharSet.Auto)]
        public static extern bool FreeLibrary(IntPtr lib);
        [DllImport("user32", CharSet = CharSet.Auto)]
        public static extern int LoadString(IntPtr hInstance, uint uId, StringBuilder buffer, int bufferMax);
    }
}
