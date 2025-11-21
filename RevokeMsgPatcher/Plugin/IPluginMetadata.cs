using System;
using System.Collections.Generic;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 插件元数据接口
    /// </summary>
    public interface IPluginMetadata
    {
        /// <summary>
        /// 插件唯一标识符
        /// </summary>
        string Id { get; }

        /// <summary>
        /// 插件名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 插件版本
        /// </summary>
        string Version { get; }

        /// <summary>
        /// 插件作者
        /// </summary>
        string Author { get; }

        /// <summary>
        /// 插件描述
        /// </summary>
        string Description { get; }

        /// <summary>
        /// 插件创建时间
        /// </summary>
        DateTime CreatedTime { get; }

        /// <summary>
        /// 支持的应用名称（如WeChat、QQ）
        /// </summary>
        string AppName { get; }

        /// <summary>
        /// 支持的最低版本
        /// </summary>
        string MinVersion { get; }

        /// <summary>
        /// 支持的最高版本
        /// </summary>
        string MaxVersion { get; }

        /// <summary>
        /// 插件文件哈希（用于完整性校验）
        /// </summary>
        string Hash { get; }

        /// <summary>
        /// 哈希算法（如SHA256）
        /// </summary>
        string HashAlgorithm { get; }

        /// <summary>
        /// 插件签名
        /// </summary>
        string Signature { get; }

        /// <summary>
        /// 插件优先级
        /// </summary>
        int Priority { get; }
    }
}