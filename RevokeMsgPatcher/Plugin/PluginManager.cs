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
                    }
                    else
                    {
                        _pluginStatuses[pluginId] = PluginLoadStatus.Failed;
                    }
                }
                catch (Exception ex)
                {
                    _pluginStatuses[pluginId] = PluginLoadStatus.Failed;
                    // 记录日志
                    LogUtil.LogError(string.Format("加载JSON插件 {0} 失败: {1}", pluginId, ex.Message));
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
                            _pluginStatuses[Path.GetFileNameWithoutExtension(dllFile)] = PluginLoadStatus.Loaded;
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
                    LogUtil.LogError(string.Format("加载DLL插件 {0} 失败: {1}", pluginId, ex.Message));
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
                    LogUtil.LogError(string.Format("匹配插件失败: {0}", ex.Message));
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
                _pluginStatuses[pluginId] = PluginLoadStatus.Loaded;
            }
        }
    }
}