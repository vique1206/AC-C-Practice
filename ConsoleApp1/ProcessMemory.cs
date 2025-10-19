using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ACProg
{
    public class ProcessMemory
    {
        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(
       int dwDesiredAccess,
       bool bInheritHandle,
       int dwProcessID
       );

        [DllImport("kernel32.dll")]
        public static extern bool ReadProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            int dwSize,
            out int lpNumberOfBytesRead
            );

        [DllImport("kernel32.dll")]
        public static extern bool WriteProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            int nSize,
            out int lpNumberOfBytesWritten
            );

        public const int PROCESS_ALL_ACCESS = 0x1F0FFF;

        public static int GetProcessIDByName(string processName)
        {
            foreach (var process in Process.GetProcessesByName(processName.Replace(".exe", "")))
            {
                return process.Id;
            }
            return 0;
        }

        public static IntPtr GetProcessBaseAddressByName(string processName)
        {
            foreach (var process in Process.GetProcessesByName(processName.Replace(".exe", "")))
            {
                if (process.MainModule == null)
                {
                    return 0;
                }
                return process.MainModule.BaseAddress;
            }
            return 0;
        }
        public static int ReadIntFromMemory(IntPtr processHandle, IntPtr address)
        {
            byte[] buffer = new byte[sizeof(int)];
            int bytesread;
            ReadProcessMemory(processHandle, address, buffer, buffer.Length, out bytesread);
            return BitConverter.ToInt32(buffer, 0);
        }

        public static bool ReadBoolFromMemory(IntPtr processHandle, IntPtr address, int targetvalue)
        {
            byte[] buffer = new byte[8];
            int bytesread;
            ReadProcessMemory(processHandle, address, buffer, buffer.Length, out bytesread);
            return BitConverter.ToBoolean(buffer, targetvalue);
        }

        public static float ReadFloatFromMemory(IntPtr processHandle, IntPtr address)
        {
            byte[] buffer = new byte[sizeof(float)];
            int bytesread;
            ReadProcessMemory(processHandle, address, buffer, buffer.Length, out bytesread);
            return BitConverter.ToSingle(buffer, 0);
        }
        public static string ReadStringFromMemory(IntPtr processHandle, IntPtr address)
        {
            string value = "";
            byte[] buffer = new byte[16];
            int bytesread;
            ReadProcessMemory(processHandle, address, buffer, buffer.Length, out bytesread);
            foreach (byte i in buffer)
            {
                value += (char)i;
            }
            return value;
        }

        public static void WriteIntToMemory(IntPtr processHandle, IntPtr address, int value)
        {
            byte[] buffer = BitConverter.GetBytes(value);
            int bytesWritten;
            WriteProcessMemory(processHandle, address, buffer, buffer.Length, out bytesWritten);
        }

        public static void WriteFloatToMemory(IntPtr processHandle, IntPtr address, float value)
        {
            byte[] buffer = BitConverter.GetBytes(value);
            int bytesWritten;
            WriteProcessMemory(processHandle, address, buffer, buffer.Length, out bytesWritten);
        }

    }
}
