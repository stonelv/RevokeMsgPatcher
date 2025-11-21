using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using RevokeMsgPatcher.Plugin;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 内存补丁器实现
    /// </summary>
    public class MemoryPatcher : IMemoryPatcher
    {
        private Process _targetProcess;
        private IntPtr _processHandle;
        private Dictionary<long, MemoryPatchInfo> _appliedPatches;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MemoryPatcher()
        {
            _appliedPatches = new Dictionary<long, MemoryPatchInfo>();
        }

        /// <summary>
        /// 打开目标进程
        /// </summary>
        /// <param name="processName">进程名</param>
        /// <returns>是否成功打开</returns>
        public bool OpenProcess(string processName)
        {
            var processes = Process.GetProcessesByName(processName);
            if (processes.Length == 0)
                return false;

            _targetProcess = processes[0];
            return OpenProcessInternal(_targetProcess.Id);
        }

        /// <summary>
        /// 打开目标进程
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <returns>是否成功打开</returns>
        public bool OpenProcess(int processId)
        {
            try
            {
                _targetProcess = Process.GetProcessById(processId);
                return OpenProcessInternal(processId);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 打开进程内部实现
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <returns>是否成功打开</returns>
        private bool OpenProcessInternal(int processId)
        {
            _processHandle = NativeMethods.OpenProcess(NativeMethods.ProcessAccessFlags.All,
                false, processId);
            return _processHandle != IntPtr.Zero;
        }

        /// <summary>
        /// 关闭进程
        /// </summary>
        public void CloseProcess()
        {
            if (_processHandle != IntPtr.Zero)
            {
                NativeMethods.CloseHandle(_processHandle);
                _processHandle = IntPtr.Zero;
            }
            _targetProcess = null;
        }

        /// <summary>
        /// 读取内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="length">读取长度</param>
        /// <returns>读取到的数据</returns>
        public byte[] ReadMemory(long address, int length)
        {
            if (_processHandle == IntPtr.Zero) return null;

            byte[] buffer = new byte[length];
            int bytesRead;

            if (NativeMethods.ReadProcessMemory(_processHandle, (IntPtr)address, buffer,
                length, out bytesRead) && bytesRead == length)
            {
                return buffer;
            }

            return null;
        }

        /// <summary>
        /// 写入内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="data">要写入的数据</param>
        /// <returns>是否写入成功</returns>
        public bool WriteMemory(long address, byte[] data)
        {
            if (_processHandle == IntPtr.Zero || data == null) return false;

            int bytesWritten;
            return NativeMethods.WriteProcessMemory(_processHandle, (IntPtr)address, data,
                data.Length, out bytesWritten) && bytesWritten == data.Length;
        }

        /// <summary>
        /// 修改内存保护
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="length">长度</param>
        /// <param name="protect">保护权限</param>
        /// <param name="oldProtect">旧的保护权限</param>
        /// <returns>是否成功</returns>
        public bool VirtualProtect(long address, int length, uint protect, out uint oldProtect)
        {
            if (_processHandle == IntPtr.Zero) {
                oldProtect = 0;
                return false;
            }

            return NativeMethods.VirtualProtectEx(_processHandle, (IntPtr)address, (IntPtr)length,
                protect, out oldProtect);
        }

        /// <summary>
        /// 应用补丁
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="patchData">补丁数据</param>
        /// <returns>是否成功</returns>
        public bool ApplyPatch(long address, byte[] patchData)
        {
            if (_processHandle == IntPtr.Zero || patchData == null) return false;

            // 保存原始数据
            byte[] originalData = ReadMemory(address, patchData.Length);
            if (originalData == null) return false;

            // 修改内存保护
            uint oldProtect;
            if (!VirtualProtect(address, patchData.Length, NativeMethods.PageExecuteReadWrite, out oldProtect))
                return false;

            // 写入补丁数据
            bool success = WriteMemory(address, patchData);

            // 恢复内存保护
            uint unused;
            VirtualProtect(address, patchData.Length, oldProtect, out unused);

            if (success)
            {
                // 记录补丁信息
                var patchInfo = new MemoryPatchInfo
                {
                    Address = address,
                    OriginalData = originalData,
                    PatchData = patchData,
                    AppliedTime = DateTime.Now,
                    IsRestored = false
                };
                _appliedPatches[address] = patchInfo;
            }

            return success;
        }

        /// <summary>
        /// 恢复原始内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <returns>是否成功</returns>
        public bool RestoreOriginal(long address)
        {
            if (_processHandle == IntPtr.Zero || !_appliedPatches.ContainsKey(address))
                return false;

            var patchInfo = _appliedPatches[address];
            if (patchInfo.IsRestored) return false;

            // 修改内存保护
            uint oldProtect;
            if (!VirtualProtect(address, patchInfo.OriginalData.Length, NativeMethods.PageExecuteReadWrite, out oldProtect))
                return false;

            // 恢复原始数据
            bool success = WriteMemory(address, patchInfo.OriginalData);

            // 恢复内存保护
            uint unused;
            VirtualProtect(address, patchInfo.OriginalData.Length, oldProtect, out unused);

            if (success)
            {
                patchInfo.IsRestored = true;
                patchInfo.AppliedTime = DateTime.Now;
            }

            return success;
        }

        /// <summary>
        /// 查找内存中的字节序列
        /// </summary>
        /// <param name="pattern">查找模式</param>
        /// <param name="mask">掩码</param>
        /// <returns>找到的地址列表</returns>
        public List<long> FindPattern(byte[] pattern, byte[] mask)
        {
            var result = new List<long>();
            if (_targetProcess == null || pattern == null || mask == null || pattern.Length != mask.Length)
                return result;

            try
            {
                foreach (ProcessModule module in _targetProcess.Modules)
                {
                    var moduleBase = (long)module.BaseAddress;
                    var moduleSize = (int)module.ModuleMemorySize;

                    byte[] moduleData = ReadMemory(moduleBase, moduleSize);
                    if (moduleData == null) continue;

                    var matches = FuzzyMatcher.FindBytesWithMask(moduleData, pattern, mask, 0, moduleSize);
                    foreach (var offset in matches)
                    {
                        result.Add(moduleBase + offset);
                    }
                }
            }
            catch { /* 忽略异常 */ }

            return result;
        }

        /// <summary>
        /// 查找内存中的字节序列
        /// </summary>
        /// <param name="pattern">查找模式（十六进制字符串，空格分隔）</param>
        /// <returns>找到的地址列表</returns>
        public List<long> FindPattern(string pattern)
        {
            // 简单实现，将十六进制字符串转换为字节数组
            // 实际应用中需要支持掩码
            var bytes = ByteUtil.StringToBytes(pattern);
            var mask = new byte[bytes.Length];
            for (int i = 0; i < bytes.Length; i++)
            {
                mask[i] = bytes[i] == 0x00 ? (byte)0x00 : (byte)0xFF; // 简单处理，0x00表示通配符
            }

            return FindPattern(bytes, mask);
        }

        /// <summary>
        /// 获取已应用的补丁列表
        /// </summary>
        /// <returns>补丁列表</returns>
        public List<MemoryPatchInfo> GetAppliedPatches()
        {
            return new List<MemoryPatchInfo>(_appliedPatches.Values);
        }

        /// <summary>
        /// 本地方法定义
        /// </summary>
        private static class NativeMethods
        {
            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern IntPtr OpenProcess(ProcessAccessFlags dwDesiredAccess,
                bool bInheritHandle, int dwProcessId);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool CloseHandle(IntPtr hObject);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
                byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
                byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

            [DllImport("kernel32.dll", SetLastError = true)]
            public static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress,
                IntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

            [Flags]
            public enum ProcessAccessFlags : uint
            {
                All = 0x1F0FFF,
                Terminate = 0x1,
                CreateThread = 0x2,
                VirtualMemoryOperation = 0x8,
                VirtualMemoryRead = 0x10,
                VirtualMemoryWrite = 0x20,
                DuplicateHandle = 0x40,
                CreateProcess = 0x80,
                SetQuota = 0x100,
                SetInformation = 0x200,
                QueryInformation = 0x400,
                QueryLimitedInformation = 0x1000,
                Synchronize = 0x100000
            }

            public const uint PageExecuteRead = 0x20;
            public const uint PageExecuteReadWrite = 0x40;
            public const uint PageReadWrite = 0x04;
        }
    }
}