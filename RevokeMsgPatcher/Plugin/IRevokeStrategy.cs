using System; using System.Collections.Generic; using RevokeMsgPatcher.Model;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 撤回策略接口
    /// </summary>
    public interface IRevokeStrategy
    {
        /// <summary>
        /// 定位目标撤回函数
    /// </summary>
    /// <param name="filePath">目标文件路径</param>
    /// <param name="fileVersion">目标文件版本</param>
    /// <returns>找到的函数地址列表</returns>
    List<long> LocateRevokeFunctions(string filePath, string fileVersion);

    /// <summary>
    /// 获取补丁信息
    /// </summary>
    /// <returns>补丁替换模式列表</returns>
    List<ReplacePattern> GetPatchPatterns();

    /// <summary>
    /// 验证补丁是否已应用
    /// </summary>
    /// <param name="filePath">目标文件路径</param>
    /// <returns>是否已应用补丁</returns>
    bool IsPatchApplied(string filePath);

    /// <summary>
    /// 应用补丁
    /// </summary>
    /// <param name="filePath">目标文件路径</param>
    /// <returns>是否应用成功</returns>
    bool ApplyPatch(string filePath);

    /// <summary>
    /// 恢复原始文件
    /// </summary>
    /// <param name="filePath">目标文件路径</param>
    /// <returns>是否恢复成功</returns>
    bool RestoreOriginal(string filePath);
}