using System;
using System.Collections.Generic;
using System.Linq;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// Hook注册表
    /// 用于管理不同插件对同一地址的Hook，处理冲突
    /// </summary>
    public class HookRegistry
    {
        private static readonly Lazy<HookRegistry> _instance = new Lazy<HookRegistry>(() => new HookRegistry());

        /// <summary>
        /// 单例实例
        /// </summary>
        public static HookRegistry Instance => _instance.Value;

        /// <summary>
        /// 地址 -> (插件ID -> 优先级)
        /// </summary>
        private Dictionary<long, SortedDictionary<int, List<string>>> _hookRegistry;

        /// <summary>
        /// 构造函数
        /// </summary>
        private HookRegistry()
        {
            _hookRegistry = new Dictionary<long, SortedDictionary<int, List<string>>>();
        }

        /// <summary>
        /// 注册Hook
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="pluginId">插件ID</param>
        /// <param name="priority">优先级（值越大优先级越高）</param>
        /// <returns>是否注册成功</returns>
        public bool RegisterHook(long address, string pluginId, int priority)
        {
            lock (_hookRegistry)
            {
                if (!_hookRegistry.ContainsKey(address))
                {
                    _hookRegistry[address] = new SortedDictionary<int, List<string>>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
                }

                var pluginRegistry = _hookRegistry[address];

                // 检查是否已经注册过相同插件
                foreach (var entry in pluginRegistry)
                {
                    if (entry.Value.Contains(pluginId))
                    {
                        return false; // 已注册，不允许重复
                    }
                }

                // 添加到对应优先级
                if (!pluginRegistry.ContainsKey(priority))
                {
                    pluginRegistry[priority] = new List<string>();
                }

                pluginRegistry[priority].Add(pluginId);
                return true;
            }
        }

        /// <summary>
        /// 取消注册Hook
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="pluginId">插件ID</param>
        /// <returns>是否取消成功</returns>
        public bool UnregisterHook(long address, string pluginId)
        {
            lock (_hookRegistry)
            {
                if (!_hookRegistry.ContainsKey(address))
                    return false;

                var pluginRegistry = _hookRegistry[address];

                foreach (var entry in pluginRegistry)
                {
                    if (entry.Value.Remove(pluginId))
                    {
                        // 如果该优先级下没有插件了，移除该优先级
                        if (entry.Value.Count == 0)
                        {
                            pluginRegistry.Remove(entry.Key);
                        }
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// 获取指定地址的最高优先级插件
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <returns>最高优先级插件列表</returns>
        public List<string> GetHighestPriorityPlugins(long address)
        {
            lock (_hookRegistry)
            {
                if (!_hookRegistry.ContainsKey(address))
                    return new List<string>();

                var pluginRegistry = _hookRegistry[address];
                if (pluginRegistry.Count == 0)
                    return new List<string>();

                // 返回最高优先级的插件列表
                return pluginRegistry.First().Value;
            }
        }

        /// <summary>
        /// 检查是否有冲突
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <param name="pluginId">插件ID</param>
        /// <param name="priority">优先级</param>
        /// <returns>是否有冲突</returns>
        public bool HasConflict(long address, string pluginId, int priority)
        {
            lock (_hookRegistry)
            {
                if (!_hookRegistry.ContainsKey(address))
                    return false;

                var pluginRegistry = _hookRegistry[address];

                // 检查是否有相同或更高优先级的插件
                foreach (var entry in pluginRegistry)
                {
                    if (entry.Key > priority)
                    {
                        return true; // 有更高优先级的插件
                    }

                    if (entry.Key == priority && entry.Value.Contains(pluginId))
                    {
                        return true; // 相同优先级的同一插件
                    }

                    // 由于是按优先级降序排列，后面的优先级会更低，无需检查
                    break;
                }

                return false;
            }
        }

        /// <summary>
        /// 获取所有注册的地址
        /// </summary>
        /// <returns>地址列表</returns>
        public List<long> GetRegisteredAddresses()
        {
            lock (_hookRegistry)
            {
                return new List<long>(_hookRegistry.Keys);
            }
        }

        /// <summary>
        /// 获取指定地址的所有插件
        /// </summary>
        /// <param name="address">内存地址</param>
        /// <returns>插件ID列表</returns>
        public List<string> GetAllPluginsForAddress(long address)
        {
            lock (_hookRegistry)
            {
                if (!_hookRegistry.ContainsKey(address))
                    return new List<string>();

                var result = new List<string>();
                foreach (var entry in _hookRegistry[address])
                {
                    result.AddRange(entry.Value);
                }
                return result;
            }
        }

        /// <summary>
        /// 清除所有注册
        /// </summary>
        public void Clear()
        {
            lock (_hookRegistry)
            {
                _hookRegistry.Clear();
            }
        }
    }
}