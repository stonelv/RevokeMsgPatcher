# 插件系统设计文档

## 1. 系统架构

### 1.1 插件接口层
- **IPluginMetadata**：插件元数据接口，定义了插件的基本信息（ID、名称、版本、支持范围等）
- **IRevokeStrategy**：撤回策略接口，定义了定位撤回函数、获取补丁信息、应用和恢复补丁的方法
- **IProtocolAdapter**：协议适配接口，用于处理不同应用的消息协议
- **IMemoryPatcher**：内存补丁接口，用于在内存中修改应用程序（可Mock，方便测试）

### 1.2 插件实现层
- **Plugin**：插件基类，实现了IRevokeStrategy接口
- **JsonBasedPlugin**：基于JSON配置的插件实现，使用配置文件定义补丁规则
- **自定义DLL插件**：实现Plugin类，支持更复杂的逻辑

### 1.3 插件管理层
- **PluginManager**：插件加载、卸载、管理的核心类，负责：
  - 扫描Plugins目录下的JSON和DLL文件
  - 验证插件完整性（哈希校验）
  - 加载插件元数据
  - 创建插件实例
  - 管理插件生命周期

## 2. 插件生命周期

### 2.1 加载阶段
1. **扫描**：PluginManager扫描指定目录下的所有JSON和DLL文件
2. **验证**：
   - 验证JSON格式完整性
   - 检查DLL是否实现了IRevokeStrategy接口
   - 计算并验证应用程序哈希值
3. **加载**：
   - 解析JSON配置文件或加载DLL程序集
   - 创建插件实例
   - 将插件添加到已加载插件列表

### 2.2 运行阶段
1. **选择**：根据应用名称和版本选择适用插件
2. **定位**：调用插件的LocateRevokeFunctions方法定位目标函数
3. **补丁**：调用插件的GetPatchPatterns方法获取补丁信息并应用
4. **拦截**：补丁应用成功后，插件开始拦截撤回消息

### 2.3 卸载阶段
1. **恢复**：调用插件的RestoreOriginal方法恢复原始指令
2. **清理**：移除插件实例并清理资源
3. **禁用**：将插件标记为已卸载

## 3. 插件结构

### 3.1 JSON配置文件插件格式
```json
{
  "Id": "WeChat3.9",
  "Name": "WeChat 3.9.x.x 撤回消息补丁",
  "Version": "1.0.0",
  "Author": "RevokeMsgPatcher Team",
  "Description": "支持微信PC版3.9.x.x的消息撤回拦截",
  "CreatedTime": "2023-10-01T00:00:00",
  "AppName": "WeChat",
  "MinVersion": "3.9.0.0",
  "MaxVersion": "3.9.9.9",
  "Hash": "",
  "ReplacePatterns": [
    {
      "Search": "E8 ?? ?? ?? ?? 48 8B D8 48 8B CB E8 ?? ?? ?? ??",
      "Replace": "90 90 90 90 90 48 8B D8 48 8B CB E8 ?? ?? ?? ??",
      "Category": "RevokeMsg",
      "Tips": "拦截撤回消息"
    }
  ]
}
```

### 3.2 元数据字段说明
| 字段名 | 类型 | 描述 |
|-------|------|------|
| Id | 字符串 | 插件唯一标识符 |
| Name | 字符串 | 插件名称 |
| Version | 字符串 | 插件版本号 |
| Author | 字符串 | 插件作者 |
| Description | 字符串 | 插件功能描述 |
| CreatedTime | DateTime | 插件创建时间 |
| AppName | 字符串 | 目标应用程序名称 |
| MinVersion | 字符串 | 支持的最低应用版本 |
| MaxVersion | 字符串 | 支持的最高应用版本 |
| Hash | 字符串 | 应用程序文件哈希值（用于验证） |

### 3.3 补丁模式字段说明
| 字段名 | 类型 | 描述 |
|-------|------|------|
| Search | 字符串 | 要查找的字节特征码 |
| Replace | 字符串 | 要替换的字节序列 |
| Category | 字符串 | 功能分类 |
| Tips | 字符串 | 功能说明 |

## 4. 如何新增插件

### 4.1 JSON配置文件插件
1. **创建文件**：在Plugins目录下创建一个新的JSON文件
2. **填写元数据**：按照上述格式填写插件的基本信息
3. **定义补丁**：添加至少一个补丁模式
4. **计算哈希**：（可选）计算目标应用程序的哈希值
5. **放置插件**：将文件放入Plugins目录

### 4.2 DLL插件
1. **创建项目**：创建一个类库项目
2. **引用**：引用RevokeMsgPatcher.Plugin命名空间
3. **实现接口**：实现IRevokeStrategy接口的所有方法
4. **编译**：将项目编译为DLL文件
5. **放置插件**：将DLL文件放入Plugins目录

## 5. 异常处理与回退机制

### 5.1 加载失败处理
- **格式错误**：JSON格式无效或DLL不满足接口要求
- **版本不匹配**：插件不支持当前应用版本
- **哈希验证失败**：应用程序文件已被修改
- **处理策略**：记录日志并标记插件为失败状态

### 5.2 执行失败处理
- **函数定位失败**：无法找到目标撤回函数
- **补丁应用失败**：内存修改失败
- **协议解析失败**：无法处理消息协议
- **处理策略**：记录日志并调用RestoreOriginal方法回退

### 5.3 安全回退保障
- 所有补丁操作都支持恢复原始指令
- 单个插件失败不会影响其他插件
- 失败插件会被自动禁用
- 详细日志记录便于问题定位

## 6. 插件系统特点

### 6.1 可扩展性
- 支持JSON和DLL两种插件类型
- 新应用版本只需添加新插件
- 无需重新编译主程序

### 6.2 安全性
- 插件异常隔离，不会导致主程序崩溃
- 哈希验证确保应用程序完整性
- 严格的接口约束限制插件行为

### 6.3 易用性
- JSON插件无需编程知识
- 详细的文档和示例
- 自动加载机制

### 6.4 可测试性
- IMemoryPatcher接口支持Mock测试
- 插件系统本身可独立测试
- 提供测试工具类

## 7. 插件开发示例

### 7.1 JSON插件示例
```json
{
  "Id": "QQ9.5",
  "Name": "QQ 9.5.x 撤回消息补丁",
  "Version": "1.0.0",
  "Author": "RevokeMsgPatcher Team",
  "Description": "支持QQ PC版9.5.x的消息撤回拦截",
  "CreatedTime": "2023-10-01T00:00:00",
  "AppName": "QQ",
  "MinVersion": "9.5.0.0",
  "MaxVersion": "9.5.9.9",
  "Hash": "",
  "ReplacePatterns": [
    {
      "Search": "E8 ?? ?? ?? ?? 83 C4 10 C3",
      "Replace": "E8 ?? ?? ?? ?? 90 90 90 C3",
      "Category": "RevokeMsg",
      "Tips": "拦截QQ撤回消息"
    }
  ]
}
```

### 7.2 DLL插件示例
```csharp
using System;
using System.Collections.Generic;
using RevokeMsgPatcher.Plugin;
using RevokeMsgPatcher.Model;

namespace QQRevokePlugin
{
    public class QQRevokePlugin : Plugin
    {
        public override IPluginMetadata Metadata => new PluginMetadata
        {
            Id = "QQ9.5",
            Name = "QQ 9.5.x 撤回消息补丁",
            Version = "1.0.0",
            Author = "RevokeMsgPatcher Team",
            Description = "支持QQ PC版9.5.x的消息撤回拦截",
            CreatedTime = DateTime.Now,
            AppName = "QQ",
            MinVersion = "9.5.0.0",
            MaxVersion = "9.5.9.9",
            Hash = ""
        };

        public override List<IntPtr> LocateRevokeFunctions(IntPtr hProcess) => throw new NotImplementedException();

        public override List<ReplacePattern> GetPatchPatterns() => new List<ReplacePattern>
        {
            new ReplacePattern
            {
                Search = new byte[] { 0xE8, 0x00, 0x00, 0x00, 0x00, 0x83, 0xC4, 0x10, 0xC3 },
                Replace = new byte[] { 0xE8, 0x00, 0x00, 0x00, 0x00, 0x90, 0x90, 0x90, 0xC3 },
                Category = "RevokeMsg",
                Tips = "拦截QQ撤回消息"
            }
        };

        // 实现其他接口方法...
    }
}
```