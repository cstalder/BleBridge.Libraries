using System;
using System.IO;
using System.Runtime.InteropServices;

namespace BleApi.Discover.net
{
    public static class Kernel32Api
    {
        #region Public Fields

        public static IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

        #endregion

        #region Public Static Methods
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        public static extern bool CloseHandle([In, MarshalAs(UnmanagedType.SysInt)] IntPtr hObject);
        
        //https://docs.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew
        [return: MarshalAs(UnmanagedType.SysInt)]
        [DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr CreateFileW(
            [In, MarshalAs(UnmanagedType.LPWStr)] string filename,
            [In, MarshalAs(UnmanagedType.U4)] FileAccess access,
            [In, MarshalAs(UnmanagedType.U4)] FileShare share,
            [In, MarshalAs(UnmanagedType.SysInt)] IntPtr securityAttributes,
            [In, MarshalAs(UnmanagedType.U4)] FileMode creationDisposition,
            [In, MarshalAs(UnmanagedType.U4)] FileAttributes flagsAndAttributes,
            [In, MarshalAs(UnmanagedType.SysInt)] IntPtr templateFile
        );

        #endregion

    }
}
