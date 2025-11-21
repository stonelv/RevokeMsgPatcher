using System; using System.Collections.Generic; using RevokeMsgPatcher.Plugin;

namespace RevokeMsgPatcher.Tests
{
    /// <summary>
    /// 插件系统测试类
    /// </summary>
    class PluginSystemTest
    {
        public static void RunTests()
        {
            Console.WriteLine("=== 插件系统测试 ===");

            // 测试1: 加载插件
            Console.WriteLine("\n1. 测试加载插件...");
            var pluginManager = new PluginManager();
            pluginManager.LoadPlugins();
            var loadedPlugins = pluginManager.GetLoadedPlugins();
            Console.WriteLine(string.Format("已加载 {0} 个插件", loadedPlugins.Count));

            // 测试2: 查看插件状态
            Console.WriteLine("\n2. 测试插件状态...");
            var pluginStatuses = pluginManager.GetPluginStatuses();
            foreach (var status in pluginStatuses)
            {
                Console.WriteLine(string.Format("插件 {0}: {1}", status.Key, status.Value));
            }

            // 测试3: 获取微信3.9.x.x匹配的插件
            Console.WriteLine("\n3. 测试获取匹配插件...");
            var matchingPlugins = pluginManager.GetMatchingPlugins("WeChat", "3.9.5.81");
            Console.WriteLine(string.Format("找到 {0} 个匹配微信3.9.5.81的插件", matchingPlugins.Count));

            // 测试4: 验证插件功能
            Console.WriteLine("\n4. 测试插件功能...");
            foreach (var plugin in matchingPlugins)
            {
                if (plugin is JsonBasedPlugin jsonPlugin)
                {
                    var metadata = jsonPlugin.Metadata;
                    Console.WriteLine(string.Format("插件: {0} ({1})", metadata.Name, metadata.Version));
                    Console.WriteLine(string.Format("作者: {0}", metadata.Author));
                    Console.WriteLine(string.Format("描述: {0}", metadata.Description));
                    Console.WriteLine(string.Format("支持版本: {0} - {1}", metadata.MinVersion, metadata.MaxVersion));

                    var patterns = jsonPlugin.GetPatchPatterns();
                    Console.WriteLine(string.Format("包含 {0} 个补丁模式", patterns.Count));
                    foreach (var pattern in patterns)
                    {
                        Console.WriteLine(string.Format("模式: {0} -> {1} ({2})", BitConverter.ToString(pattern.Search), BitConverter.ToString(pattern.Replace), pattern.Tips));
                    }
                }
            }

            Console.WriteLine("\n=== 插件系统测试完成 ===");
        }
    }
}