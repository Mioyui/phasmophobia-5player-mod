# 🎮 恐鬼症五人联机 Mod - 最终部署指南

## ✅ 已完成的工作

### 阶段1：环境搭建 ✅
- ✅ BepInEx IL2CPP be.764 已安装（支持 Unity 2022.3 metadata v31）
- ✅ Il2CppDumper 成功提取游戏程序集
- ✅ 所有依赖程序集已准备就绪

### 阶段2：代码分析 ✅
- ✅ 定位核心限制：`RoomOptions.MaxPlayers = 4`
- ✅ 确认网络架构：Photon Unity Networking (P2P)
- ✅ 识别关键类：LobbyController, ServerManager, RoomOptions

### 阶段3：Mod 开发 ✅
- ✅ 完整的 C# 插件项目已创建
- ✅ 三层 Harmony 补丁策略实现
- ✅ 自动化构建脚本编写完成

---

## 🚀 下一步操作

### 步骤 1: 安装 .NET SDK（必须）

当前系统只有 .NET Runtime，无法编译项目。需要安装 SDK：

**下载 .NET 8.0 SDK**：
- 官方地址: https://dotnet.microsoft.com/download/dotnet/8.0
- 选择 **SDK x64**（不是 Runtime）
- 直接下载: https://dotnet.microsoft.com/download/dotnet/thank-you/sdk-8.0.404-windows-x64-installer

**安装后验证**：
```powershell
dotnet --version
dotnet --list-sdks
```

应该看到类似：
```
8.0.404
8.0.404 [C:\Program Files\dotnet\sdk]
```

---

### 步骤 2: 编译 Mod

打开 PowerShell，执行：

```powershell
cd D:\web\Phasmophobia\Phasmophobia5PlayerMod
.\build.ps1
```

**编译成功的输出**：
```
[1/4] 检查 .NET SDK...
✓ .NET SDK 已安装

[2/4] 还原 NuGet 包...
✓ 依赖还原完成

[3/4] 编译项目 (Release)...
✓ 编译成功

[4/4] 验证输出...
✓ 编译输出: bin\Release\net6.0\Phasmophobia5PlayerMod.dll
✓ 已自动复制到游戏目录

构建完成！
```

如果构建脚本不工作，手动执行：
```powershell
dotnet restore
dotnet build -c Release
```

然后手动复制 DLL：
```powershell
Copy-Item "bin\Release\net6.0\Phasmophobia5PlayerMod.dll" -Destination "D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\"
```

---

### 步骤 3: 测试 Mod

#### 3.1 启动游戏
1. 启动恐鬼症
2. 会出现一个 **BepInEx 控制台窗口**（黑色命令行窗口）
3. 等待游戏完全加载到主菜单

#### 3.2 检查 Mod 是否加载
在 BepInEx 控制台中应该看到：
```
[Info   : Phasmophobia5PlayerMod] Plugin com.github.phasmophobia5player is loaded!
[Info   : Phasmophobia5PlayerMod] Harmony patches applied successfully!
```

**如果没有看到**，检查日志文件：
```
D:\steam\steamapps\common\Phasmophobia\BepInEx\LogOutput.log
```

#### 3.3 测试五人联机

**⚠️ 重要：所有玩家都必须安装此 mod！**

1. **房主操作**：
   - 创建多人游戏房间
   - 选择地图和难度
   - 观察 BepInEx 控制台，应该看到：
     ```
     [Info] Intercepted MaxPlayers = 4, changing to 5
     ```

2. **其他玩家**：
   - 通过房间代码加入
   - 第 5 个玩家应该能成功加入

3. **验证**：
   - 检查大厅中是否显示 5 个玩家（UI 可能显示不完整）
   - 进入游戏，确认 5 个玩家都能正常游玩

---

## 🔍 故障排除

### 问题 1：Mod 未加载
**症状**：控制台没有 "Plugin ... is loaded!" 消息

**解决方案**：
1. 确认 DLL 在正确位置：
   ```
   D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\Phasmophobia5PlayerMod.dll
   ```
2. 检查 `BepInEx\LogOutput.log` 中的错误
3. 确认 BepInEx 版本是 be.764 或更高

### 问题 2：编译错误 "找不到类型"
**症状**：编译时报错找不到 `RoomOptions` 或其他类型

**解决方案**：
1. 确认 DummyDll 路径存在：
   ```powershell
   Test-Path "D:\web\Phasmophobia\tools\dump_output\DummyDll\PhotonRealtime.dll"
   ```
2. 如果路径不存在，重新运行 `install.ps1`

### 问题 3：仍然只能 4 人
**症状**：第 5 个玩家无法加入

**可能原因**：
1. **不是所有玩家都安装了 mod**
   - 解决：确保房主和所有玩家都安装 mod
   
2. **补丁未生效**
   - 检查日志中是否有 "Intercepted MaxPlayers" 消息
   - 如果没有，可能是 Harmony 补丁失败
   
3. **服务器端验证**
   - 如果官方服务器验证房间参数，mod 可能被拒绝
   - 目前未知是否有此限制，需要测试

### 问题 4：游戏崩溃
**症状**：加载 mod 后游戏崩溃

**解决方案**：
1. 立即删除 mod：
   ```powershell
   Remove-Item "D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\Phasmophobia5PlayerMod.dll"
   ```
2. 验证游戏完整性（Steam → 游戏属性 → 本地文件 → 验证完整性）
3. 如果还崩溃，删除整个 BepInEx 文件夹，重新安装

### 问题 5：UI 显示不完整
**症状**：第 5 个玩家加入了，但 UI 只显示 4 个槽位

**说明**：这是已知限制。游戏的 UI 只设计了 4 个玩家卡片。

**当前状态**：
- 第 5 个玩家可以正常游玩
- 但在大厅中可能看不到第 5 个玩家的卡片
- 这需要额外的 UI 补丁（未实现）

---

## 📊 测试清单

在确认 mod 工作正常前，请测试以下项目：

- [ ] BepInEx 控制台出现 "Plugin ... is loaded!"
- [ ] 控制台出现 "Harmony patches applied successfully!"
- [ ] 创建房间时出现 "Intercepted MaxPlayers = 4, changing to 5"
- [ ] 第 5 个玩家能成功加入房间
- [ ] 进入游戏后 5 个玩家都能看到彼此
- [ ] 5 个玩家都能正常移动和互动
- [ ] 游戏机制（任务、鬼魂）正常运作

---

## ⚠️ 重要警告

### 使用风险
1. **封号风险**：修改游戏可能违反服务条款，导致账号被封禁
2. **兼容性**：游戏更新后 mod 可能失效或导致崩溃
3. **稳定性**：5 人游玩可能暴露游戏设计中的 bug
4. **公平性**：在公共匹配中使用可能被视为作弊

### 建议
- ✅ **仅在私人房间使用**
- ✅ **仅与朋友游玩**
- ❌ **不要在公共匹配中使用**
- ❌ **不要用于刷成就或排行榜**

---

## 📁 文件位置汇总

```
项目源码:
D:\web\Phasmophobia\Phasmophobia5PlayerMod\

编译输出:
D:\web\Phasmophobia\Phasmophobia5PlayerMod\bin\Release\net6.0\Phasmophobia5PlayerMod.dll

游戏 Mod 目录:
D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\

BepInEx 日志:
D:\steam\steamapps\common\Phasmophobia\BepInEx\LogOutput.log

工具和程序集:
D:\web\Phasmophobia\tools\
├── dump_output\DummyDll\          ← 游戏程序集引用
├── Il2CppDumper\                   ← 逆向工具
└── BepInEx_764\                    ← 新版 BepInEx
```

---

## 🎉 完成后

测试成功后，请告诉我结果！我会根据反馈进行优化和调整。

如果遇到问题，请提供：
1. 完整的 `LogOutput.log` 文件内容
2. 错误截图（如果有）
3. 详细的操作步骤

祝游戏愉快！🎮👻
