using System; using System.Collections.Generic;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 内存补丁器接口
    /// </summary>
    public interface IMemoryPatcher
    {
        /// <summary>
        /// 打开目标进程
        /// </summary>
        /// <param name="processName">进程名</param>
        /// <returns>是否成功打开</returns>
        bool OpenProcess(string processName);

        /// <summary>
        /// 打开目标进程
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <returns>是否成功打开</returns>
        bool OpenProcess(int processId);

        /// <summary>
        /// 关闭进程
        /// </summary>
        void CloseProcess();

        /// <summary>
        /// 读取内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="length">读取长度</param>
        /// <returns>读取到的数据</returns>
        byte[] ReadMemory(long address, int length);

        /// <summary>
        /// 写入内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="data">要写入的数据</param>
        /// <returns>是否写入成功</returns>
        bool WriteMemory(long address, byte[] data);

        /// <summary>
        /// 修改内存保护
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="length">长度</param>
        /// <param name="protect">保护权限</param>
        /// <param name="oldProtect">旧的保护权限</param>
        /// <returns>是否成功</returns>
        bool VirtualProtect(long address, int length, uint protect, out uint oldProtect);

        /// <summary>
        /// 应用补丁
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="patchData">补丁数据</param>
        /// <returns>是否成功</returns>
        bool ApplyPatch(long address, byte[] patchData);

        /// <summary>
        /// 恢复原始内存
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <returns>是否成功</returns>
        bool RestoreOriginal(long address);

        /// <summary>
        /// 查找内存中的字节序列
        /// </summary>
        /// <param name="pattern">查找模式</param>
        /// <param name="mask">掩码</param>
        /// <returns>找到的地址列表</returns>
        List<long> FindPattern(byte[] pattern, byte[] mask);

        /// <summary>
        /// 查找内存中的字节序列
        /// </summary>
        /// <param name="pattern">查找模式（十六进制字符串，空格分隔）</param>
        /// <returns>找到的地址列表</returns>
        List<long> FindPattern(string pattern);

        /// <summary>
        /// 获取已应用的补丁列表
        /// </summary>
        /// <returns>补丁列表</returns>
        List<MemoryPatchInfo> GetAppliedPatches();
    }

    /// <summary>
    /// 内存补丁信息
    /// </summary>
    public class MemoryPatchInfo
    {
        /// <summary>
        /// 补丁地址
        /// </summary>
        public long Address { get; set; }

        /// <summary>
        /// 原始数据
        /// </summary>
        public byte[] OriginalData { get; set; }

        /// <summary>
        /// 补丁数据
        /// </summary>
        public byte[] PatchData { get; set; }

        /// <summary>
        /// 应用时间
        /// </summary>
        public DateTime AppliedTime { get; set; }

        /// <summary>
        /// 是否已恢复
        /// </summary>
        public bool IsRestored { get; set; }
    }
}