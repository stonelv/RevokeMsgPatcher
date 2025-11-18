# 插件系统设计文档

## 1. 系统架构

### 1.1 插件接口层
- IPluginMetadata：插件元数据接口
- IRevokeStrategy：撤回策略接口
- IProtocolAdapter：协议适配接口
- IMemoryPatcher：内存补丁接口

### 1.2 插件实现层
- Plugin：插件基类
- JsonBasedPlugin：基于JSON配置的插件实现
- 自定义DLL插件：实现Plugin类

### 1.3 插件管理层
- PluginManager：插件加载、卸载、管理

## 2. 插件生命周期

1. **加载阶段**：
   - 扫描Plugins目录下的JSON和DLL文件
   - 验证插件完整性（哈希校验）
   - 加载插件元数据
   - 创建插件实例

2. **运行阶段**：
   - 根据应用名称和版本选择适用插件
   - 调用插件的撤回策略
   - 应用补丁

3. **卸载阶段**：
   - 移除插件实例
   - 清理资源
   - 恢复原始数据

## 3. 如何新增插件

### 3.1 JSON配置文件插件

1. 创建JSON配置文件，遵循IPluginMetadata和ReplacePattern格式
2. 计算文件哈希并填写到Hash字段
3. 将文件放入Plugins目录

### 3.2 DLL插件

1. 创建类库项目，引用RevokeMsgPatcher.exe
2. 实现Plugin基类
3. 实现所需的接口方法
4. 将编译后的DLL放入Plugins目录

## 4. 安全机制

- 插件隔离：异常捕获机制
- 完整性校验：文件哈希
- 版本匹配：严格的版本范围检查
- 失败回退：加载失败或匹配失败时自动禁用插件
- 日志记录：详细记录每个插件的状态和操作