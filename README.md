# Phasmophobia 五人联机补丁

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 6.0](https://img.shields.io/badge/.NET-6.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/6.0)

恐鬼症（Phasmophobia）五人联机补丁 - 突破原版四人联机限制，支持五人同时游玩。

A mod for Phasmophobia that enables 5-player co-op gameplay, breaking the original 4-player limit.

---

## ⚠️ 免责声明 / Disclaimer

**中文**：
- 本项目仅供学习和研究目的
- 使用此补丁可能违反游戏服务条款
- 可能导致账号被封禁
- 使用者需自行承担所有风险
- **强烈建议仅在私人房间与朋友使用**

**English**:
- This project is for educational and research purposes only
- Using this mod may violate the game's Terms of Service
- May result in account bans
- Use at your own risk
- **Strongly recommended for private lobbies with friends only**

---

## 🚀 快速开始 / Quick Start

### 方式1: 自动补丁脚本（推荐）

**下载** `patch_dll_fast.ps1` 脚本并运行：

```powershell
# 以管理员身份运行 PowerShell
.\patch_dll_fast.ps1
```

**完成！** 脚本会自动备份并修改游戏文件。

### 方式2: 手动修改

查看详细教程：[INSTALLATION_GUIDE.md](INSTALLATION_GUIDE.md)

---

## ✨ 功能特性 / Features

- ✅ 支持 5 人同时联机游玩
- ✅ 直接修改游戏 DLL 文件，无需额外加载器
- ✅ 自动备份原文件
- ✅ 适用于 Unity 2022.3.40 IL2CPP 版本
- ✅ 所有玩家安装后即可游玩

---

## 📋 系统要求 / Requirements

- **游戏**: Phasmophobia (Steam)
- **平台**: Windows 10/11
- **版本**: Unity 2022.3.40f1
- **重要**: 所有玩家都必须安装补丁

---

## 📖 完整安装教程 / Full Installation Guide

详见 [INSTALLATION_GUIDE.md](INSTALLATION_GUIDE.md)

### 简要步骤

1. **备份游戏文件**（脚本自动完成）
2. **修改 `GameAssembly.dll`**（将 10 个位置的 `04` 改为 `05`）
3. **启动游戏测试**

---

## 🎮 使用方法 / Usage

1. **所有玩家必须安装补丁**
2. 房主创建多人房间
3. 其他玩家通过房间代码加入
4. 第 5 个玩家可以成功加入

---

## 🐛 已知限制 / Known Limitations

1. **UI 显示问题**
   - 游戏 UI 只有 4 个玩家槽位
   - 第 5 个玩家可以游玩，但 UI 可能无法完整显示

2. **出生点**
   - 地图可能只有 4 个设计好的出生点
   - 第 5 个玩家可能在同一位置生成

3. **游戏平衡**
   - 任务难度未针对 5 人平衡
   - 可能影响游戏体验

4. **游戏更新**
   - 每次游戏更新会覆盖补丁
   - 需要重新打补丁

---

## 🔄 恢复原文件 / Restore Original

### 使用备份

```powershell
Copy-Item "GameAssembly.dll.backup" -Destination "GameAssembly.dll" -Force
```

### 或通过 Steam

```
Steam → 库 → 右键恐鬼症 → 属性 → 本地文件 → 验证游戏文件完整性
```

---

## 🛠️ 技术细节 / Technical Details

### 工作原理

补丁修改了 `Photon.Realtime.RoomOptions.MaxPlayers` 字段的赋值指令：

```assembly
; 原始代码
mov byte ptr [reg+12h], 04h   ; MaxPlayers = 4

; 修改后
mov byte ptr [reg+12h], 05h   ; MaxPlayers = 5
```

### 修改位置

共修改 10 个位置，包括：
- `PhotonNetwork.CreateRoom`
- `PhotonNetwork.JoinOrCreateRoom`
- 其他房间初始化函数

### 为什么需要所有玩家安装？

- Photon 网络会验证房间配置
- 客户端和服务器端都需要一致的人数限制
- 否则会导致连接失败或不兼容

---

## 📂 项目结构 / Project Structure

```
Phasmophobia-5Player-Mod/
├── patch_dll_fast.ps1              # 快速补丁脚本（推荐）
├── INSTALLATION_GUIDE.md           # 详细安装教程
├── README.md                       # 本文件
├── LICENSE                         # MIT 许可证
├── Phasmophobia5PlayerMod/         # BepInEx Mod 源代码（研究用）
│   ├── Plugin.cs
│   └── PluginInfo.cs
├── Phasmophobia5PlayerPatcher/     # 内存补丁工具（研究用）
├── tools/                          # 开发工具
│   ├── Il2CppDumper/               # IL2CPP 分析工具
│   └── dump_output/                # 游戏程序集分析结果
└── docs/                           # 技术文档
    ├── IDA_ANALYSIS_GUIDE.md       # IDA Pro 分析指南
    ├── BYPASS_DETECTION_GUIDE.md   # 反作弊分析
    └── ANTI_CHEAT_ANALYSIS.md      # 技术障碍分析
```

---

## 🔍 故障排除 / Troubleshooting

### 问题：游戏无法启动

**解决**：
1. 恢复备份文件
2. 通过 Steam 验证游戏完整性
3. 确认游戏版本是否匹配

### 问题：第 5 个玩家无法加入

**解决**：
1. 检查所有玩家是否都安装了补丁
2. 确认补丁正确应用（10 个位置都修改了）
3. 尝试重新创建房间

### 问题：游戏崩溃

**解决**：
1. 立即恢复备份文件
2. 检查游戏版本是否更新
3. 重新下载补丁脚本

---

## 🧪 开发与贡献 / Development

本项目展示了完整的 IL2CPP Unity 游戏 modding 流程：

### 技术栈
- **Il2CppDumper** - 提取游戏程序集
- **IDA Pro** - 逆向分析
- **BepInEx** - Mod 加载框架（研究用）
- **Harmony** - 运行时补丁（研究用）

### 从源码构建

查看 [DEVELOPMENT.md](docs/DEVELOPMENT.md) 获取详细开发文档。

---

## 📝 更新日志 / Changelog

### v1.0.0 (2026-06-13)

- ✅ 初始版本
- ✅ 支持五人联机
- ✅ 提供自动补丁脚本
- ✅ 完整的安装教程

---

## 🙏 致谢 / Credits

- [BepInEx](https://github.com/BepInEx/BepInEx) - IL2CPP Modding 框架
- [Harmony](https://github.com/pardeike/Harmony) - 运行时补丁库
- [Il2CppDumper](https://github.com/Perfare/Il2CppDumper) - IL2CPP 逆向工具
- Photon Unity Networking - 网络框架
- 社区贡献者

---

## ⚖️ 法律声明 / Legal

本项目与 Kinetic Games（恐鬼症开发商）无关。Phasmophobia 是 Kinetic Games 的商标。

This project is not affiliated with Kinetic Games. Phasmophobia is a trademark of Kinetic Games.

---

## 📞 支持 / Support

- **安装问题**: 查看 [INSTALLATION_GUIDE.md](INSTALLATION_GUIDE.md)
- **技术问题**: 查看 [Issues](../../issues)
- **贡献代码**: 查看 [CONTRIBUTING.md](CONTRIBUTING.md)

---

## 📜 许可证 / License

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件。

---

**⚠️ 再次提醒**：使用此补丁可能违反游戏服务条款，仅供学习研究，使用风险自负。
