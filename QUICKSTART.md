# 快速开始指南

## 📋 当前状态

### ✅ 已准备就绪
- BepInEx IL2CPP v6.0.0-pre.2 已下载 (28MB)
- Il2CppDumper v6.7.46 已下载并解压
- 安装脚本已创建
- 项目文档已完成

### ⚠️ 需要手动操作
- **安装 .NET 6.0 Desktop Runtime**（必须）

## 🚀 立即开始

### 步骤 1: 安装 .NET 6.0 Runtime

1. 访问官方下载页面：
   ```
   https://dotnet.microsoft.com/download/dotnet/6.0
   ```

2. 下载 **Desktop Runtime** Windows x64 版本
   - 直接下载链接: https://dotnet.microsoft.com/download/dotnet/thank-you/runtime-desktop-6.0.35-windows-x64-installer

3. 运行安装程序并完成安装

4. 验证安装（打开新的 PowerShell 窗口）：
   ```powershell
   dotnet --list-runtimes
   ```
   应该看到类似：`Microsoft.NETCore.App 6.0.x`

### 步骤 2: 运行安装脚本

在 PowerShell 中执行：

```powershell
cd D:\web\Phasmophobia
.\install.ps1
```

**如果提示权限问题**，使用管理员权限运行 PowerShell：
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
.\install.ps1
```

### 步骤 3: 首次运行游戏

1. 启动恐鬼症游戏
2. 游戏会启动稍慢（BepInEx 正在初始化）
3. 查看控制台窗口，应该看到 BepInEx 的日志输出
4. 正常进入游戏后关闭

### 步骤 4: 验证 BepInEx 安装

检查以下文件是否已生成：
```
D:\steam\steamapps\common\Phasmophobia\
  ├── BepInEx\
  │   ├── core\
  │   ├── config\
  │   ├── plugins\          ← 未来放置 mod 的位置
  │   └── LogOutput.log     ← 日志文件
  ├── doorstop_config.ini
  └── winhttp.dll
```

## 📊 安装脚本功能说明

自动化安装脚本 (`install.ps1`) 会执行以下操作：

1. ✅ **检查 .NET 6.0 运行时** - 确保环境满足要求
2. ✅ **验证游戏目录** - 检查游戏文件完整性
3. ✅ **备份游戏文件** - 自动备份关键文件（可回滚）
4. ✅ **安装 BepInEx** - 将 BepInEx 框架复制到游戏目录
5. ✅ **提取程序集** - 使用 Il2CppDumper 分析游戏代码
6. ✅ **生成开发文件** - 为 mod 开发准备必要的引用文件

## 🔍 安装后检查清单

运行完安装脚本后，验证以下内容：

- [ ] BepInEx 目录已创建
- [ ] LogOutput.log 文件存在且有内容
- [ ] 工具目录中有 `dump_output` 文件夹
- [ ] `dump_output` 中有 `dump.cs` 和 `DummyDll` 文件夹
- [ ] 游戏可以正常启动（虽然会慢一点）

## 📝 下一阶段预览

安装完成后，开发流程将进入：

### 阶段 2: 代码分析
- 分析提取的 C# 伪代码
- 搜索玩家管理相关的类：
  - `PlayerManager`
  - `NetworkManager`
  - `LobbyManager`
  - `RoomSettings`
- 定位4人限制的代码位置

### 阶段 3: Mod 开发
- 创建 BepInEx 插件项目
- 使用 Harmony 库 Hook 关键方法
- 修改玩家数量限制
- 扩展UI和网络同步逻辑

### 阶段 4: 测试
- 本地测试5人连接
- 验证游戏机制正常运作
- 调试和优化

## ⚠️ 重要提示

### 风险警告
- ✋ **可能违反游戏 EULA**
- ✋ **可能导致账号封禁**
- ✋ **仅建议在私人服务器使用**
- ✋ **游戏更新会导致 mod 失效**

### 备份重要
安装脚本会自动备份，但建议手动额外备份整个游戏目录。

## 🆘 故障排除

### 问题：游戏无法启动
**解决方案**：
1. 删除游戏目录中的 `BepInEx` 文件夹
2. 删除 `doorstop_config.ini` 和 `winhttp.dll`
3. 从备份恢复游戏文件
4. 验证游戏完整性（Steam 右键游戏 → 属性 → 本地文件 → 验证完整性）

### 问题：看不到 BepInEx 控制台
**解决方案**：
编辑 `BepInEx\config\BepInEx.cfg`：
```ini
[Logging.Console]
Enabled = true
```

### 问题：Il2CppDumper 提取失败
**解决方案**：
1. 确认 .NET 6.0 已正确安装
2. 以管理员权限运行
3. 临时关闭杀毒软件

## 📞 获取帮助

如遇到问题，请查看：
- BepInEx 日志: `D:\steam\steamapps\common\Phasmophobia\BepInEx\LogOutput.log`
- 操作日志: `D:\web\Phasmophobia\.claude\operations-log.md`
- 项目文档: `D:\web\Phasmophobia\README.md`

## 🎯 准备好了吗？

完成上述步骤后，告诉我 "安装完成"，我将继续进行代码分析和 mod 开发！
