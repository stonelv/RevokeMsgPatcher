using System;
using System.Collections.Generic;
using System.Linq;

namespace RevokeMsgPatcher.Utils
{
    /// <summary>
    /// 统计信息类
    /// </summary>
    public class Statistics
    {
        private static readonly Lazy<Statistics> _instance = new Lazy<Statistics>(() => new Statistics());

        /// <summary>
        /// 单例实例
        /// </summary>
        public static Statistics Instance => _instance.Value;

        private readonly object _lock = new object();

        // 统计信息
        private int _pluginsLoadedCount;
        private int _pluginsFailedCount;
        private int _patchAppliedCount;
        private int _patchRestoredCount;
        private int _revokeEventsIntercepted;
        private int _conflictsDetected;
        private string _lastError;
        private DateTime _lastErrorTime;

        // 插件加载结果
        private readonly List<PluginLoadResult> _pluginLoadResults;

        // 策略执行结果
        private readonly List<StrategyExecutionResult> _strategyExecutionResults;

        /// <summary>
        /// 构造函数
        /// </summary>
        private Statistics()
        {
            _pluginLoadResults = new List<PluginLoadResult>();
            _strategyExecutionResults = new List<StrategyExecutionResult>();
        }

        #region 公共属性

        /// <summary>
        /// 成功加载的插件数量
        /// </summary>
        public int PluginsLoadedCount
        {
            get { lock (_lock) return _pluginsLoadedCount; }
        }

        /// <summary>
        /// 加载失败的插件数量
        /// </summary>
        public int PluginsFailedCount
        {
            get { lock (_lock) return _pluginsFailedCount; }
        }

        /// <summary>
        /// 成功应用的补丁数量
        /// </summary>
        public int PatchAppliedCount
        {
            get { lock (_lock) return _patchAppliedCount; }
        }

        /// <summary>
        /// 成功恢复的补丁数量
        /// </summary>
        public int PatchRestoredCount
        {
            get { lock (_lock) return _patchRestoredCount; }
        }

        /// <summary>
        /// 拦截的撤回事件数量
        /// </summary>
        public int RevokeEventsIntercepted
        {
            get { lock (_lock) return _revokeEventsIntercepted; }
        }

        /// <summary>
        /// 检测到的冲突数量
        /// </summary>
        public int ConflictsDetected
        {
            get { lock (_lock) return _conflictsDetected; }
        }

        /// <summary>
        /// 最后一个错误信息
        /// </summary>
        public string LastError
        {
            get { lock (_lock) return _lastError; }
        }

        /// <summary>
        /// 最后一个错误发生的时间
        /// </summary>
        public DateTime LastErrorTime
        {
            get { lock (_lock) return _lastErrorTime; }
        }

        /// <summary>
        /// 插件加载结果列表
        /// </summary>
        public List<PluginLoadResult> PluginLoadResults
        {
            get { lock (_lock) return new List<PluginLoadResult>(_pluginLoadResults); }
        }

        /// <summary>
        /// 策略执行结果列表
        /// </summary>
        public List<StrategyExecutionResult> StrategyExecutionResults
        {
            get { lock (_lock) return new List<StrategyExecutionResult>(_strategyExecutionResults); }
        }

        #endregion

        #region 公共方法

        /// <summary>
        /// 增加成功加载的插件数量
        /// </summary>
        public void IncrementPluginsLoaded()
        {
            lock (_lock)
            {
                _pluginsLoadedCount++;
            }
        }

        /// <summary>
        /// 增加加载失败的插件数量
        /// </summary>
        public void IncrementPluginsFailed()
        {
            lock (_lock)
            {
                _pluginsFailedCount++;
            }
        }

        /// <summary>
        /// 增加成功应用的补丁数量
        /// </summary>
        public void IncrementPatchApplied()
        {
            lock (_lock)
            {
                _patchAppliedCount++;
            }
        }

        /// <summary>
        /// 增加成功恢复的补丁数量
        /// </summary>
        public void IncrementPatchRestored()
        {
            lock (_lock)
            {
                _patchRestoredCount++;
            }
        }

        /// <summary>
        /// 增加拦截的撤回事件数量
        /// </summary>
        public void IncrementRevokeEvents()
        {
            lock (_lock)
            {
                _revokeEventsIntercepted++;
            }
        }

        /// <summary>
        /// 增加检测到的冲突数量
        /// </summary>
        public void IncrementConflicts()
        {
            lock (_lock)
            {
                _conflictsDetected++;
            }
        }

        /// <summary>
        /// 设置最后一个错误信息
        /// </summary>
        /// <param name="errorMessage">错误信息</param>
        public void SetLastError(string errorMessage)
        {
            lock (_lock)
            {
                _lastError = errorMessage;
                _lastErrorTime = DateTime.Now;
            }
        }

        /// <summary>
        /// 记录插件加载结果
        /// </summary>
        /// <param name="pluginId">插件ID</param>
        /// <param name="pluginName">插件名称</param>
        /// <param name="success">是否成功</param>
        /// <param name="errorMessage">错误信息</param>
        public void AddPluginLoadResult(string pluginId, string pluginName, bool success, string errorMessage = null)
        {
            lock (_lock)
            {
                _pluginLoadResults.Add(new PluginLoadResult
                {
                    PluginId = pluginId,
                    PluginName = pluginName,
                    Success = success,
                    ErrorMessage = errorMessage,
                    Time = DateTime.Now
                });

                if (success)
                {
                    _pluginsLoadedCount++;
                }
                else
                {
                    _pluginsFailedCount++;
                    SetLastError(errorMessage);
                }
            }
        }

        /// <summary>
        /// 记录策略执行结果
        /// </summary>
        /// <param name="pluginId">插件ID</param>
        /// <param name="strategyName">策略名称</param>
        /// <param name="success">是否成功</param>
        /// <param name="addressesFound">找到的地址数量</param>
        /// <param name="errorMessage">错误信息</param>
        public void AddStrategyExecutionResult(string pluginId, string strategyName, bool success, int addressesFound = 0, string errorMessage = null)
        {
            lock (_lock)
            {
                _strategyExecutionResults.Add(new StrategyExecutionResult
                {
                    PluginId = pluginId,
                    StrategyName = strategyName,
                    Success = success,
                    AddressesFound = addressesFound,
                    ErrorMessage = errorMessage,
                    Time = DateTime.Now
                });

                if (!success)
                {
                    SetLastError(errorMessage);
                }
            }
        }

        /// <summary>
        /// 重置统计信息
        /// </summary>
        public void Reset()
        {
            lock (_lock)
            {
                _pluginsLoadedCount = 0;
                _pluginsFailedCount = 0;
                _patchAppliedCount = 0;
                _patchRestoredCount = 0;
                _revokeEventsIntercepted = 0;
                _conflictsDetected = 0;
                _lastError = null;
                _lastErrorTime = DateTime.MinValue;
                _pluginLoadResults.Clear();
                _strategyExecutionResults.Clear();
            }
        }

        /// <summary>
        /// 获取统计信息的字符串表示
        /// </summary>
        /// <returns>统计信息字符串</returns>
        public override string ToString()
        {
            lock (_lock)
            {
                return $"插件加载: {_pluginsLoadedCount} 成功, {_pluginsFailedCount} 失败\n" +
                       $"补丁应用: {_patchAppliedCount} 次, 恢复: {_patchRestoredCount} 次\n" +
                       $"撤回事件拦截: {_revokeEventsIntercepted} 次\n" +
                       $"冲突检测: {_conflictsDetected} 次\n" +
                       $"最后错误: {(string.IsNullOrEmpty(_lastError) ? "无" : $"{_lastError} ({_lastErrorTime:yyyy-MM-dd HH:mm:ss})")}";
            }
        }

        #endregion
    }

    /// <summary>
    /// 插件加载结果
    /// </summary>
    public class PluginLoadResult
    {
        /// <summary>
        /// 插件ID
        /// </summary>
        public string PluginId { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime Time { get; set; }
    }

    /// <summary>
    /// 策略执行结果
    /// </summary>
    public class StrategyExecutionResult
    {
        /// <summary>
        /// 插件ID
        /// </summary>
        public string PluginId { get; set; }

        /// <summary>
        /// 策略名称
        /// </summary>
        public string StrategyName { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 找到的地址数量
        /// </summary>
        public int AddressesFound { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime Time { get; set; }
    }
}