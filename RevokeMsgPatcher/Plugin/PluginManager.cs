using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using RevokeMsgPatcher.Model; using RevokeMsgPatcher.Utils;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 插件管理器
    /// </summary>
    public class PluginManager
    {
        private readonly string _pluginsDirectory;
        private readonly List<IRevokeStrategy> _loadedPlugins = new List<IRevokeStrategy>();
        private readonly Dictionary<string, PluginLoadStatus> _pluginStatuses = new Dictionary<string, PluginLoadStatus>();

        /// <summary>
        /// 插件加载状态
        /// </summary>
        public enum PluginLoadStatus
        {
            NotLoaded,
            Loaded,
            VersionMismatch,
            Failed,
            Disabled
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="pluginsDirectory">插件目录</param>
        public PluginManager(string pluginsDirectory = "Plugins")
        {
            _pluginsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pluginsDirectory);
            if (!Directory.Exists(_pluginsDirectory))
            {
                Directory.CreateDirectory(_pluginsDirectory);
            }
        }

        /// <summary>
        /// 扫描并加载所有插件
        /// </summary>
        public void LoadPlugins()
        {
            _loadedPlugins.Clear();
            _pluginStatuses.Clear();

            // 加载JSON插件
            LoadJsonPlugins();

            // 加载DLL插件
            LoadDllPlugins();
        }

        /// <summary>
        /// 加载JSON格式的插件
        /// </summary>
        private void LoadJsonPlugins()
        {
            string[] jsonFiles = Directory.GetFiles(_pluginsDirectory, "*.json", SearchOption.TopDirectoryOnly);

            foreach (string jsonFile in jsonFiles)
            {
                string pluginId = Path.GetFileNameWithoutExtension(jsonFile);
                try
                {
                    var plugin = new JsonBasedPlugin(jsonFile);
                    if (plugin.VerifyIntegrity())
                    {
                        _loadedPlugins.Add(plugin);
                        _pluginStatuses[pluginId] = PluginLoadStatus.Loaded;
                        Logger.Instance.Info(string.Format("成功加载JSON插件: {0}", pluginId));
                        Statistics.Instance.AddPluginLoadResult(pluginId, plugin.Metadata.Name, true);
                    }
                    else
                    {
                        _pluginStatuses[pluginId] = PluginLoadStatus.Failed;
                        Logger.Instance.Error(string.Format("JSON插件完整性校验失败: {0}", pluginId));
                        Statistics.Instance.AddPluginLoadResult(pluginId, pluginId, false, "完整性校验失败");
                    }
                }
                catch (Exception ex)
                {
                    _pluginStatuses[pluginId] = PluginLoadStatus.Failed;
                    // 记录日志
                    Logger.Instance.Error(string.Format("加载JSON插件 {0} 失败: {1}", pluginId, ex.Message), ex);
                    Statistics.Instance.AddPluginLoadResult(pluginId, pluginId, false, ex.Message);
                }
            }
        }

        /// <summary>
        /// 加载DLL格式的插件
        /// </summary>
        private void LoadDllPlugins()
        {
            string[] dllFiles = Directory.GetFiles(_pluginsDirectory, "*.dll", SearchOption.TopDirectoryOnly);

            foreach (string dllFile in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFile(dllFile);
                    Type[] types = assembly.GetTypes();

                    foreach (Type type in types)
                    {
                        if (typeof(IRevokeStrategy).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                        {
                            IRevokeStrategy plugin = (IRevokeStrategy)Activator.CreateInstance(type);
                            _loadedPlugins.Add(plugin);
                            string pluginId = Path.GetFileNameWithoutExtension(dllFile);
                            _pluginStatuses[pluginId] = PluginLoadStatus.Loaded;
                            Logger.Instance.Info(string.Format("成功加载DLL插件: {0}", pluginId));
                            Statistics.Instance.AddPluginLoadResult(pluginId, plugin.Metadata.Name, true);
                        }
                        else if (typeof(IPluginMetadata).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                        {
                            // 处理仅包含元数据的插件
                        }
                    }
                }
                catch (Exception ex)
                {
                    string pluginId = Path.GetFileNameWithoutExtension(dllFile);
                    _pluginStatuses[pluginId] = PluginLoadStatus.Failed;
                    // 记录日志
                    Logger.Instance.Error(string.Format("加载DLL插件 {0} 失败: {1}", pluginId, ex.Message), ex);
                    Statistics.Instance.AddPluginLoadResult(pluginId, pluginId, false, ex.Message);
                }
            }
        }

        /// <summary>
        /// 获取所有已加载的插件
        /// </summary>
        /// <returns>插件列表</returns>
        public List<IRevokeStrategy> GetLoadedPlugins()
        {
            return new List<IRevokeStrategy>(_loadedPlugins);
        }

        /// <summary>
        /// 根据应用名称和版本获取匹配的插件
        /// </summary>
        /// <param name="appName">应用名称</param>
        /// <param name="version">版本</param>
        /// <returns>匹配的插件列表</returns>
        public List<IRevokeStrategy> GetMatchingPlugins(string appName, string version)
        {
            var matchingPlugins = new List<IRevokeStrategy>();

            foreach (var plugin in _loadedPlugins)
            {
                try
                {
                    if (plugin is JsonBasedPlugin jsonPlugin)
                    {
                        var metadata = jsonPlugin.Metadata as PluginMetadata;
                        if (metadata != null && metadata.AppName.Equals(appName, StringComparison.OrdinalIgnoreCase))
                        {
                            if (VersionUtil.IsVersionInRange(version, metadata.MinVersion, metadata.MaxVersion))
                            {
                                matchingPlugins.Add(plugin);
                            }
                            else
                            {
                                string pluginId = metadata.Id;
                                if (!_pluginStatuses.ContainsKey(pluginId))
                                    _pluginStatuses[pluginId] = PluginLoadStatus.VersionMismatch;
                            }
                        }
                    }
                    // 处理其他类型的插件
                }
                catch (Exception ex)
                {
                    Logger.Instance.Error(string.Format("匹配插件失败: {0}", ex.Message), ex);
                }
            }

            return matchingPlugins;
        }

        /// <summary>
        /// 获取插件状态
        /// </summary>
        /// <returns>插件状态字典</returns>
        public Dictionary<string, PluginLoadStatus> GetPluginStatuses()
        {
            return new Dictionary<string, PluginLoadStatus>(_pluginStatuses);
        }

        /// <summary>
        /// 卸载所有插件
        /// </summary>
        public void UnloadPlugins()
        {
            _loadedPlugins.Clear();
            _pluginStatuses.Clear();
        }

        /// <summary>
        /// 刷新插件列表
        /// </summary>
        public void RefreshPlugins()
        {
            UnloadPlugins();
            LoadPlugins();
        }

        /// <summary>
        /// 获取插件目录
        /// </summary>
        /// <returns>插件目录路径</returns>
        public string GetPluginsDirectory()
        {
            return _pluginsDirectory;
        }

        /// <summary>
        /// 禁用指定插件
        /// </summary>
        /// <param name="pluginId">插件ID</param>
        public void DisablePlugin(string pluginId)
        {
            if (_pluginStatuses.ContainsKey(pluginId))
            {
                _pluginStatuses[pluginId] = PluginLoadStatus.Disabled;
            }
        }

        /// <summary>
        /// 启用指定插件
        /// </summary>
        /// <param name="pluginId">插件ID</param>
        public void EnablePlugin(string pluginId)
        {
            if (_pluginStatuses.ContainsKey(pluginId))
            {
                _pluginStatuses[pluginId] = PluginLoadStatus.NotLoaded;
                // 重新加载插件
                LoadPlugins();
            }
        }

        /// <summary>
        /// 验证插件的完整性和安全性
        /// </summary>
        /// <param name="plugin">插件</param>
        /// <returns>是否验证通过</returns>
        private bool VerifyPluginSecurity(IRevokeStrategy plugin)
        {
            try
            {
                var metadata = plugin.Metadata;
                if (metadata == null)
                {
                    Logger.Instance.Error("插件元数据为空");
                    return false;
                }

                // 检查哈希算法和哈希值
                if (!string.IsNullOrEmpty(metadata.HashAlgorithm) && !string.IsNullOrEmpty(metadata.Hash))
                {
                    string pluginPath = GetPluginPath(plugin);
                    if (string.IsNullOrEmpty(pluginPath))
                    {
                        Logger.Instance.Error("无法获取插件路径");
                        return false;
                    }

                    string computedHash = ComputeFileHash(pluginPath, metadata.HashAlgorithm);
                    if (!metadata.Hash.Equals(computedHash, StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Instance.Error(string.Format("插件哈希值不匹配: {0}", metadata.Id));
                        Statistics.Instance.AddPluginLoadResult(metadata.Id, metadata.Name, false, "哈希值不匹配");
                        return false;
                    }
                }

                // 检查签名（待实现）
                if (!string.IsNullOrEmpty(metadata.Signature))
                {
                    // TODO: 实现插件签名验证
                    Logger.Instance.Debug(string.Format("插件签名验证未实现: {0}", metadata.Id));
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.Error(string.Format("插件安全验证失败: {0}", ex.Message), ex);
                return false;
            }
        }

        /// <summary>
        /// 获取插件的路径
        /// </summary>
        /// <param name="plugin">插件</param>
        /// <returns>插件路径</returns>
        private string GetPluginPath(IRevokeStrategy plugin)
        {
            try
            {
                if (plugin is JsonBasedPlugin jsonPlugin)
                {
                    return jsonPlugin.JsonFilePath;
                }
                else
                {
                    // 获取DLL插件的路径
                    return plugin.GetType().Assembly.Location;
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 计算文件哈希
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="algorithm">哈希算法</param>
        /// <returns>哈希值</returns>
        private string ComputeFileHash(string filePath, string algorithm)
        {
            using (var stream = File.OpenRead(filePath))
            {
                var hashAlgorithm = System.Security.Cryptography.HashAlgorithm.Create(algorithm);
                if (hashAlgorithm == null)
                {
                    throw new NotSupportedException(string.Format("不支持的哈希算法: {0}", algorithm));
                }

                byte[] hashBytes = hashAlgorithm.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}