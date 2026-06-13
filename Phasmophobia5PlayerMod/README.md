# Phasmophobia 五人联机 Mod

## 项目说明
这是一个 BepInEx 插件，用于突破恐鬼症（Phasmophobia）的 4 人联机限制，支持 5 人游玩。

## 技术实现
- **框架**: BepInEx IL2CPP 6.0
- **Hook 库**: Harmony
- **目标**: Photon Unity Networking `RoomOptions.MaxPlayers`

## 项目结构
```
Phasmophobia5PlayerMod/
├── Phasmophobia5PlayerMod.csproj  - 项目文件
├── Plugin.cs                       - 主插件和 Harmony 补丁
├── PluginInfo.cs                   - 插件元数据
└── README.md                       - 本文件
```

## 编译要求

### 1. 安装 .NET SDK
需要 .NET 6.0 SDK 或更高版本：
- 下载地址: https://dotnet.microsoft.com/download/dotnet/8.0
- 选择 SDK（不是 Runtime）

验证安装：
```bash
dotnet --version
dotnet --list-sdks
```

### 2. 依赖项
项目会自动从 NuGet 下载以下依赖：
- `BepInEx.Unity.IL2CPP` (6.0.0-be.697)
- `BepInEx.PluginInfoProps` (2.1.0)

游戏程序集引用（已配置路径）：
- `Assembly-CSharp.dll`
- `PhotonRealtime.dll`
- `PhotonUnityNetworking.dll`
- `UnityEngine.CoreModule.dll`

这些 DLL 位于 `D:\web\Phasmophobia\tools\dump_output\DummyDll\`

## 编译步骤

### 方法一：使用命令行
```powershell
cd D:\web\Phasmophobia\Phasmophobia5PlayerMod
dotnet restore
dotnet build -c Release
```

编译成功后，DLL 会自动复制到：
`D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\`

### 方法二：使用 Visual Studio
1. 用 Visual Studio 2022 打开 `Phasmophobia5PlayerMod.csproj`
2. 点击"生成" → "生成解决方案"
3. 编译输出会自动复制到游戏的 plugins 目录

## 补丁策略

mod 使用三层防御策略确保 MaxPlayers 被修改为 5：

### 1. 属性 Setter 补丁
```csharp
[HarmonyPatch(typeof(RoomOptions), nameof(RoomOptions.MaxPlayers), MethodType.Setter)]
```
拦截所有对 `MaxPlayers` 的赋值，将 4 改为 5。

### 2. 构造函数补丁
```csharp
[HarmonyPatch(typeof(RoomOptions), MethodType.Constructor)]
```
在 `RoomOptions` 对象创建后，检查并修改默认值。

### 3. CreateRoom 方法补丁
```csharp
[HarmonyPatch(typeof(PhotonNetwork), nameof(PhotonNetwork.CreateRoom), ...)]
```
在实际调用 Photon 创建房间前，强制确保 `MaxPlayers = 5`。

## 使用方法

### 1. 确认环境
确保已安装：
- BepInEx IL2CPP (be.764 或更高，支持 metadata v31)
- 游戏路径: `D:\steam\steamapps\common\Phasmophobia`

### 2. 安装 mod
编译后的 `Phasmophobia5PlayerMod.dll` 应位于：
```
D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\
```

### 3. 启动游戏
1. 启动游戏，BepInEx 控制台会显示
2. 检查日志确认 mod 加载成功：
   ```
   Plugin com.github.phasmophobia5player is loaded!
   Harmony patches applied successfully!
   ```

### 4. 创建房间
- 正常创建多人游戏房间
- mod 会自动将 4 人限制改为 5 人
- 房主和其他玩家都需要安装此 mod

## 日志查看

BepInEx 日志位置：
```
D:\steam\steamapps\common\Phasmophobia\BepInEx\LogOutput.log
```

成功运行时的日志示例：
```
[Info   : Phasmophobia5PlayerMod] Plugin com.github.phasmophobia5player is loaded!
[Info   : Phasmophobia5PlayerMod] Harmony patches applied successfully!
[Info   : Phasmophobia5PlayerMod] Intercepted MaxPlayers = 4, changing to 5
[Info   : Phasmophobia5PlayerMod] CreateRoom called with MaxPlayers = 4, forcing to 5
```

## 已知限制

### 1. UI 显示问题
游戏的玩家卡片 UI 可能只显示 4 个槽位。第 5 个玩家可以加入并游玩，但 UI 可能无法正确显示。
这需要额外的 UI 补丁（未在本版本实现）。

### 2. 出生点
游戏地图的出生点可能只有 4 个。第 5 个玩家可能会在同一位置生成。
大部分地图应该有足够空间容纳 5 人，但可能需要手动移动。

### 3. 游戏机制
- 任务难度可能未针对 5 人平衡
- 某些成就或任务可能仍基于 4 人设计

### 4. 兼容性
- **所有玩家必须安装相同的 mod** 才能一起游玩
- 游戏更新后 mod 可能失效，需要重新编译

## 风险警告

⚠️ **使用此 mod 的风险**：
- 可能违反游戏的使用条款（EULA）
- 可能导致账号被封禁
- 仅建议在私人房间和朋友间使用
- 不要在公共匹配中使用

## 故障排除

### 编译错误："找不到类型或命名空间"
- 确认 DummyDll 路径正确
- 检查 `tools\dump_output\DummyDll\` 中是否有所需的 dll

### mod 未加载
- 检查 BepInEx 是否正确安装（be.764+）
- 查看 `BepInEx\LogOutput.log` 中的错误信息
- 确认 dll 在 `BepInEx\plugins\` 目录中

### 游戏崩溃
- 删除 `BepInEx\plugins\Phasmophobia5PlayerMod.dll`
- 验证游戏完整性
- 如果仍有问题，删除整个 `BepInEx` 目录

### 仍然是 4 人限制
- 检查所有玩家是否都安装了 mod
- 查看日志确认补丁是否应用成功
- 确认房主安装了 mod（房主创建房间时设置 MaxPlayers）

## 技术支持

如遇到问题，请提供：
- BepInEx 版本
- 游戏版本
- 完整的 `LogOutput.log` 文件
- 错误的详细描述

## 许可证

本项目仅供学习和研究使用。使用者需自行承担所有风险。
