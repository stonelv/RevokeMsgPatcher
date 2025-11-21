using System;
using System.Collections.Generic;
using System.IO;
using RevokeMsgPatcher.Model;
using RevokeMsgPatcher.Plugin;

namespace RevokeMsgPatcher.Matcher
{
    /// <summary>
    /// 偏移链定位器
    /// 通过特征码定位基准地址，然后通过偏移链计算目标地址
    /// </summary>
    public class OffsetChainLocator : IRevokeStrategy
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
        protected OffsetChainLocator()
        {
            Metadata = LoadMetadata();
            ProtocolAdapter = CreateProtocolAdapter();
        }

        /// <summary>
        /// 加载插件元数据
        /// </summary>
        /// <returns>插件元数据</returns>
        protected virtual IPluginMetadata LoadMetadata()
        {
            return null;
        }

        /// <summary>
        /// 创建协议适配器
        /// </summary>
        /// <returns>协议适配器</returns>
        protected virtual IProtocolAdapter CreateProtocolAdapter()
        {
            return null;
        }

        /// <summary>
        /// 定位目标撤回函数
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <param name="fileVersion">目标文件版本</param>
        /// <returns>找到的函数地址列表</returns>
        public List<long> LocateRevokeFunctions(string filePath, string fileVersion)
        {
            var result = new List<long>();
            
            if (Metadata == null || Metadata.ReplacePatterns == null)
                return result;

            // 读取文件内容
            byte[] fileContent = File.ReadAllBytes(filePath);
            
            foreach (var pattern in Metadata.ReplacePatterns)
            {
                if (pattern.OffsetChain == null || pattern.OffsetChain.Count == 0)
                    continue;

                // 先找到基准地址
                long baseAddress = FindBaseAddress(fileContent, pattern);
                if (baseAddress <= 0)
                    continue;

                // 通过偏移链计算目标地址
                long targetAddress = CalculateTargetAddress(baseAddress, pattern.OffsetChain);
                if (targetAddress > 0)
                {
                    result.Add(targetAddress);
                }
            }
            
            return result;
        }

        /// <summary>
        /// 找到基准地址
        /// </summary>
        /// <param name="fileContent">文件内容</param>
        /// <param name="pattern">替换模式</param>
        /// <returns>基准地址</returns>
        private long FindBaseAddress(byte[] fileContent, ReplacePattern pattern)
        {
            byte[] searchBytes = ByteUtil.StringToBytes(pattern.Search);
            return FuzzyMatcher.FindBytes(fileContent, searchBytes, 0, fileContent.Length);
        }

        /// <summary>
        /// 通过偏移链计算目标地址
        /// </summary>
        /// <param name="baseAddress">基准地址</param>
        /// <param name="offsetChain">偏移链</param>
        /// <returns>目标地址</returns>
        private long CalculateTargetAddress(long baseAddress, List<long> offsetChain)
        {
            long currentAddress = baseAddress;
            
            foreach (var offset in offsetChain)
            {
                currentAddress += offset;
            }
            
            return currentAddress;
        }

        /// <summary>
        /// 获取补丁信息
        /// </summary>
        /// <returns>补丁替换模式列表</returns>
        public List<ReplacePattern> GetPatchPatterns()
        {
            return Metadata?.ReplacePatterns ?? new List<ReplacePattern>();
        }

        /// <summary>
        /// 验证补丁是否已应用
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否已应用补丁</returns>
        public bool IsPatchApplied(string filePath)
        {
            // 实现补丁验证逻辑
            return false;
        }

        /// <summary>
        /// 应用补丁
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否应用成功</returns>
        public bool ApplyPatch(string filePath)
        {
            // 实现补丁应用逻辑
            return false;
        }

        /// <summary>
        /// 恢复原始文件
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否恢复成功</returns>
        public bool RestoreOriginal(string filePath)
        {
            // 实现原始文件恢复逻辑
            return false;
        }
    }
}