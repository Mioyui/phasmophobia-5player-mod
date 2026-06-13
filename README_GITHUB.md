# Phasmophobia 5-Player Mod

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 6.0](https://img.shields.io/badge/.NET-6.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/6.0)
[![BepInEx](https://img.shields.io/badge/BepInEx-6.0.0--be.764-green.svg)](https://github.com/BepInEx/BepInEx)

一个用于恐鬼症（Phasmophobia）的 BepInEx 插件，突破原版四人联机限制，支持五人同时游玩。

A BepInEx plugin for Phasmophobia that enables 5-player co-op gameplay, breaking the original 4-player limit.

## ⚠️ 免责声明 / Disclaimer

**中文**：
- 本项目仅供学习和研究目的
- 使用此 mod 可能违反游戏服务条款
- 可能导致账号被封禁
- 使用者需自行承担所有风险
- **建议仅在私人房间与朋友使用**

**English**:
- This project is for educational and research purposes only
- Using this mod may violate the game's Terms of Service
- May result in account bans
- Use at your own risk
- **Recommended for private lobbies with friends only**

## ✨ 功能特性 / Features

- ✅ 支持 5 人同时联机游玩
- ✅ 基于 BepInEx IL2CPP 框架
- ✅ 使用 Harmony 运行时补丁
- ✅ 自动修改 Photon 房间配置
- ✅ 兼容 Unity 2022.3.40 (metadata v31)

## 📋 前置要求 / Requirements

### 游戏版本 / Game Version
- Phasmophobia (Steam)
- Unity 2022.3.40f1

### 开发环境 / Development
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11

### 运行环境 / Runtime
- [BepInEx IL2CPP 6.0.0-be.764+](https://builds.bepinex.dev/projects/bepinex_be)
- 所有玩家必须安装相同版本的 mod

## 🚀 安装步骤 / Installation

### 1. 安装 BepInEx

1. 下载 [BepInEx IL2CPP](https://builds.bepinex.dev/projects/bepinex_be) (be.764 或更高)
2. 解压到游戏根目录 (例如 `D:\steam\steamapps\common\Phasmophobia`)
3. 启动游戏一次以生成配置文件

### 2. 安装 Mod

#### 方式A：下载预编译版本（推荐）
1. 从 [Releases](../../releases) 下载最新的 `Phasmophobia5PlayerMod.dll`
2. 复制到 `BepInEx\plugins\` 目录
3. 启动游戏

#### 方式B：从源码编译
```bash
# 克隆仓库
git clone https://github.com/你的用户名/Phasmophobia-5Player-Mod.git
cd Phasmophobia-5Player-Mod/Phasmophobia5PlayerMod

# 编译
dotnet build -c Release

# 复制输出
copy bin\Release\net6.0\Phasmophobia5PlayerMod.dll <游戏目录>\BepInEx\plugins\
```

### 3. 验证安装

启动游戏，检查 BepInEx 控制台（黑色窗口）中的日志：
```
[Info] Plugin com.github.phasmophobia5player is loaded!
[Info] Patched: CreateRoom(...)
[Info] Successfully patched 2 methods!
```

## 🎮 使用方法 / Usage

1. **所有玩家必须安装此 mod**
2. 房主创建多人房间
3. 其他玩家通过房间代码加入
4. 第 5 个玩家应该能成功加入

创建房间时，BepInEx 控制台会显示：
```
[Warning] Modified MaxPlayers: 4 -> 5
```

## 🔧 从源码构建 / Building from Source

### 前置准备

1. 安装 [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. 安装游戏并运行一次（生成游戏文件）
3. 安装 BepInEx IL2CPP

### 提取游戏程序集（仅开发需要）

**重要**：不要将 `dump_output` 文件夹上传到 GitHub（已在 `.gitignore` 中排除）

```bash
# 下载 Il2CppDumper
# https://github.com/Perfare/Il2CppDumper/releases

# 运行提取工具
Il2CppDumper.exe <游戏路径>\GameAssembly.dll <游戏路径>\Phasmophobia_Data\il2cpp_data\Metadata\global-metadata.dat <输出路径>

# 将 DummyDll 文件夹放置到：
# tools/dump_output/DummyDll/
```

### 编译项目

```bash
cd Phasmophobia5PlayerMod
dotnet restore
dotnet build -c Release
```

编译输出：`bin/Release/net6.0/Phasmophobia5PlayerMod.dll`

## 📂 项目结构 / Project Structure

```
Phasmophobia-5Player-Mod/
├── Phasmophobia5PlayerMod/          # Mod 源代码
│   ├── Plugin.cs                    # 主插件和 Harmony 补丁
│   ├── PluginInfo.cs                # 插件元数据
│   ├── Phasmophobia5PlayerMod.csproj # 项目文件
│   └── build.ps1                    # 构建脚本
├── .gitignore
├── LICENSE
└── README.md
```

## 🐛 已知限制 / Known Limitations

1. **UI 显示问题**
   - 游戏 UI 只有 4 个玩家槽位
   - 第 5 个玩家可以游玩，但 UI 可能无法完整显示

2. **出生点**
   - 地图可能只有 4 个设计好的出生点
   - 第 5 个玩家可能在同一位置生成

3. **游戏机制**
   - 任务难度未针对 5 人平衡
   - 某些成就可能仍基于 4 人设计

## 🔍 故障排除 / Troubleshooting

### Mod 未加载

**检查**：
- BepInEx 是否正确安装？
- DLL 是否在 `BepInEx\plugins\` 目录中？
- 查看 `BepInEx\LogOutput.log` 中的错误信息

### 仍然只能 4 人

**检查**：
- 所有玩家是否都安装了 mod？
- 日志中是否显示 "Modified MaxPlayers" 消息？
- 房主是否正确创建了房间？

### 游戏崩溃

**解决方案**：
1. 删除 `BepInEx\plugins\Phasmophobia5PlayerMod.dll`
2. 在 Steam 中验证游戏完整性
3. 如果还崩溃，删除整个 `BepInEx` 文件夹

## 🛠️ 技术实现 / Technical Details

### 工作原理

Mod 使用 Harmony 库在运行时 Hook `PhotonNetwork.CreateRoom` 方法，在房间创建前将 `RoomOptions.MaxPlayers` 从 4 修改为 5。

```csharp
// 简化的补丁代码
[HarmonyPrefix]
public static void CreateRoom_Prefix(RoomOptions roomOptions)
{
    if (roomOptions != null && roomOptions.MaxPlayers == 4)
    {
        roomOptions.MaxPlayers = 5; // 修改为 5 人
    }
}
```

### 为什么可行？

- Photon Unity Networking 原生支持最多 255 人
- 4 人限制是游戏主动设置的，而非引擎限制
- 通过运行时补丁可以安全地修改这个限制

## 📜 许可证 / License

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

## 🙏 致谢 / Credits

- [BepInEx](https://github.com/BepInEx/BepInEx) - IL2CPP Modding 框架
- [Harmony](https://github.com/pardeike/Harmony) - 运行时补丁库
- [Il2CppDumper](https://github.com/Perfare/Il2CppDumper) - IL2CPP 逆向工具
- Photon Unity Networking - 网络框架

## ⚖️ 法律声明 / Legal

本项目与 Kinetic Games（恐鬼症开发商）无关。Phasmophobia 是 Kinetic Games 的商标。

This project is not affiliated with Kinetic Games. Phasmophobia is a trademark of Kinetic Games.

## 📞 支持 / Support

如果遇到问题，请：
1. 查看 [故障排除](#-故障排除--troubleshooting) 部分
2. 搜索 [Issues](../../issues) 查看是否有类似问题
3. 创建新的 Issue 并提供详细信息：
   - BepInEx 版本
   - 游戏版本
   - 完整的日志文件
   - 错误描述

---

**⚠️ 再次提醒**：使用此 mod 可能违反游戏服务条款。仅供学习研究，使用风险自负。
