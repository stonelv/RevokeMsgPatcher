using System;
using System.Collections.Generic;
using RevokeMsgPatcher.Model;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 插件基类
    /// </summary>
    public abstract class Plugin : IRevokeStrategy
    {
        /// <summary>
        /// 插件元数据
        /// </summary>
        public IPluginMetadata Metadata { get; protected set; }

        /// <summary>
        /// 协议适配器
        /// </summary>
        public IProtocolAdapter ProtocolAdapter { get; protected set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        protected Plugin()
        {
            Metadata = LoadMetadata();
            ProtocolAdapter = CreateProtocolAdapter();
        }

        /// <summary>
        /// 加载插件元数据
        /// </summary>
        /// <returns>插件元数据</returns>
        protected abstract IPluginMetadata LoadMetadata();

        /// <summary>
        /// 创建协议适配器
        /// </summary>
        /// <returns>协议适配器</returns>
        protected abstract IProtocolAdapter CreateProtocolAdapter();

        /// <summary>
        /// 定位目标撤回函数
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <param name="fileVersion">目标文件版本</param>
        /// <returns>找到的函数地址列表</returns>
        public abstract List<long> LocateRevokeFunctions(string filePath, string fileVersion);

        /// <summary>
        /// 获取补丁信息
        /// </summary>
        /// <returns>补丁替换模式列表</returns>
        public abstract List<ReplacePattern> GetPatchPatterns();

        /// <summary>
        /// 验证补丁是否已应用
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否已应用补丁</returns>
        public abstract bool IsPatchApplied(string filePath);
    }
}