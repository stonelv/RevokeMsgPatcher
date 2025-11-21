using System; using System.Collections.Generic; using System.IO; using System.Linq; using Newtonsoft.Json; using RevokeMsgPatcher.Model; using RevokeMsgPatcher.Utils;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 基于JSON配置的插件
    /// </summary>
    public class JsonBasedPlugin : IRevokeStrategy
    {
        private PluginMetadata _metadata;
        private string _pluginFilePath;
        private Dictionary<string, byte[]> _originalDataCache = new Dictionary<string, byte[]>();

        /// <summary>
        /// 插件元数据
        /// </summary>
        public IPluginMetadata Metadata => _metadata;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="pluginFilePath">插件文件路径</param>
        public JsonBasedPlugin(string pluginFilePath)
        {
            _pluginFilePath = pluginFilePath;
            LoadMetadataFromJson();
        }

        /// <summary>
        /// 从JSON文件加载元数据
        /// </summary>
        private void LoadMetadataFromJson()
        {
            string jsonContent = File.ReadAllText(_pluginFilePath);
            _metadata = JsonConvert.DeserializeObject<PluginMetadata>(jsonContent);

            // 转换十六进制字符串为字节数组
            if (_metadata.ReplacePatterns != null)
            {
                foreach (var pattern in _metadata.ReplacePatterns)
                {
                    if (pattern.Search != null && pattern.Search.Length > 0)
                    {
                        // 如果是字符串形式的十六进制
                        if (pattern.Search is string searchStr)
                        {
                            pattern.Search = ByteUtil.HexStringToByteArray(searchStr);
                        }
                    }
                    if (pattern.Replace != null && pattern.Replace.Length > 0)
                    {
                        // 如果是字符串形式的十六进制
                        if (pattern.Replace is string replaceStr)
                        {
                            pattern.Replace = ByteUtil.HexStringToByteArray(replaceStr);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 定位目标撤回函数
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <param name="fileVersion">目标文件版本</param>
        /// <returns>找到的函数地址列表</returns>
        public List<long> LocateRevokeFunctions(string filePath, string fileVersion)
        {
            var addresses = new List<long>();
            if (!File.Exists(filePath))
                return addresses;

            try
            {
                var editor = new FileHexEditor(filePath);
                foreach (var pattern in _metadata.ReplacePatterns)
                {
                    long address = editor.SearchBytes(pattern.Search);
                    if (address > 0)
                    {
                        addresses.Add(address);
                    }
                }
                return addresses;
            }
            catch (Exception)
            {
                return addresses;
            }
        }

        /// <summary>
        /// 获取补丁信息
        /// </summary>
        /// <returns>补丁替换模式列表</returns>
        public List<ReplacePattern> GetPatchPatterns()
        {
            return _metadata.ReplacePatterns ?? new List<ReplacePattern>();
        }

        /// <summary>
        /// 验证补丁是否已应用
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否已应用补丁</returns>
        public bool IsPatchApplied(string filePath)
        {
            try
            {
                var editor = new FileHexEditor(filePath);
                foreach (var pattern in _metadata.ReplacePatterns)
                {
                    long address = editor.SearchBytes(pattern.Search);
                    if (address > 0)
                    {
                        // 检查是否已替换为新的字节
                        var currentBytes = editor.ReadBytes(address, pattern.Replace.Length);
                        if (!currentBytes.SequenceEqual(pattern.Replace))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        // 检查是否已存在替换后的字节
                        long replaceAddress = editor.SearchBytes(pattern.Replace);
                        if (replaceAddress <= 0)
                        {
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 应用补丁
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否应用成功</returns>
        public bool ApplyPatch(string filePath)
        {
            try
            {
                var editor = new FileHexEditor(filePath);
                bool allSuccess = true;

                foreach (var pattern in _metadata.ReplacePatterns)
                {
                    long address = editor.SearchBytes(pattern.Search);
                    if (address > 0)
                    {
                        // 保存原始数据
                        if (!_originalDataCache.ContainsKey(filePath))
                        {
                            _originalDataCache[filePath] = new byte[pattern.Search.Length];
                        }
                        Array.Copy(editor.ReadBytes(address, pattern.Search.Length), _originalDataCache[filePath], pattern.Search.Length);

                        // 应用补丁
                        allSuccess &= editor.ReplaceBytes(address, pattern.Replace);
                    }
                    else
                    {
                        allSuccess = false;
                    }
                }

                return allSuccess;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 恢复原始文件
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        /// <returns>是否恢复成功</returns>
        public bool RestoreOriginal(string filePath)
        {
            try
            {
                var editor = new FileHexEditor(filePath);
                bool allSuccess = true;

                foreach (var pattern in _metadata.ReplacePatterns)
                {
                    long address = editor.SearchBytes(pattern.Replace);
                    if (address > 0)
                    {
                        // 恢复原始数据
                        if (_originalDataCache.ContainsKey(filePath))
                        {
                            allSuccess &= editor.ReplaceBytes(address, _originalDataCache[filePath]);
                        }
                        else
                        {
                            // 如果没有缓存，尝试重新搜索原始模式并恢复
                            long originalAddress = editor.SearchBytes(pattern.Search);
                            if (originalAddress > 0)
                            {
                                allSuccess &= editor.ReplaceBytes(address, pattern.Search);
                            }
                            else
                            {
                                allSuccess = false;
                            }
                        }
                    }
                    else
                    {
                        allSuccess = false;
                    }
                }

                return allSuccess;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 验证插件完整性
        /// </summary>
        /// <returns>是否完整</returns>
        public bool VerifyIntegrity()
        {
            if (string.IsNullOrEmpty(_metadata.Hash))
                return true; // 没有哈希值则跳过验证

            try
            {
                string fileHash = ByteUtil.CalculateMD5(File.ReadAllBytes(_pluginFilePath));
                return fileHash.Equals(_metadata.Hash, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}