using System; using System.Collections.Generic;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 插件元数据实现
    /// </summary>
    public class PluginMetadata : IPluginMetadata
    {
        /// <summary>
        /// 插件唯一标识符
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 插件版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 插件作者
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// 插件描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 插件创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 支持的应用名称（如WeChat、QQ）
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// 支持的最低版本
        /// </summary>
        public string MinVersion { get; set; }

        /// <summary>
        /// 支持的最高版本
        /// </summary>
        public string MaxVersion { get; set; }

        /// <summary>
        /// 插件文件哈希（用于完整性校验）
        /// </summary>
        public string Hash { get; set; }

        /// <summary>
        /// 哈希算法（如SHA256）
        /// </summary>
        public string HashAlgorithm { get; set; }

        /// <summary>
        /// 插件签名
        /// </summary>
        public string Signature { get; set; }

        /// <summary>
        /// 插件优先级
        /// </summary>
        public int Priority { get; set; }

        /// <summary>
        /// 替换模式列表
        /// </summary>
        public List<Model.ReplacePattern> ReplacePatterns { get; set; }
    }
}