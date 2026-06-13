# 恐鬼症五人联机 Mod 开发日志

## 项目概览
- **目标**: 为恐鬼症游戏制作支持五人联机的 mod
- **游戏路径**: D:\steam\steamapps\common\Phasmophobia
- **技术栈**: Unity IL2CPP, BepInEx, C#
- **开始时间**: 2026-06-13

## 游戏信息分析
- **引擎**: Unity IL2CPP
- **主程序**: GameAssembly.dll (106MB)
- **元数据**: global-metadata.dat
- **网络服务**: Unity Services (Vivox 16.5.4, Authentication, CloudSave等)
- **当前限制**: 4人联机

## 任务分解
1. ✅ 任务规划完成
2. 🔄 搭建 BepInEx IL2CPP 开发环境（进行中）
3. ⏳ 使用 Il2CppDumper 提取游戏程序集
4. ⏳ 分析并定位玩家数量限制逻辑
5. ⏳ 开发五人联机 mod 插件代码
6. ⏳ 测试和验证五人联机 mod

## 环境配置进度

### 已完成
- ✅ 下载 BepInEx IL2CPP v6.0.0-pre.2 (14MB)
- ✅ 下载 Il2CppDumper v6.7.46 (406KB)
- ✅ 解压 Il2CppDumper 到工具目录
- ✅ 创建项目文档和开发指南

### 遇到的问题
- ⚠️ .NET 6.0 Runtime 未安装
  - Il2CppDumper 需要 .NET 6.0 才能运行
  - 网络下载不稳定，建议手动安装
  - 解决方案：已在 README.md 中提供安装指引

### 待完成
- ⏳ 用户手动安装 .NET 6.0 Desktop Runtime
- ⏳ BepInEx 安装到游戏目录（等待解压完成）
- ⏳ 首次运行游戏生成 BepInEx 配置

## 创建的文件

### 文档文件
1. **README.md** - 项目主文档
   - 项目概览和技术方案
   - 开发步骤详解
   - 风险警告和注意事项
   - 工具路径和参考资料

2. **QUICKSTART.md** - 快速开始指南
   - 当前状态检查清单
   - 分步安装说明
   - 故障排除指南
   - 下一阶段预览

3. **install.ps1** - 自动化安装脚本
   - .NET 环境检查
   - 游戏文件自动备份
   - BepInEx 框架安装
   - Il2CppDumper 程序集提取
   - 完整的错误处理和用户提示

### 工具准备
- **Il2CppDumper v6.7.46**: 已解压到 `D:\web\Phasmophobia\tools\Il2CppDumper\`
- **BepInEx v6.0.0-pre.2**: 已下载到 `D:\web\Phasmophobia\tools\BepInEx.zip` (28MB)

## 当前阶段总结

### 环境配置阶段（阶段1）状态
- **进度**: 90% 完成
- **阻塞点**: 需要用户安装 .NET 6.0 Runtime
- **准备就绪**: 所有工具已下载，安装脚本已创建

### 用户需要执行的操作
1. 安装 .NET 6.0 Desktop Runtime
   - 下载地址: https://dotnet.microsoft.com/download/dotnet/6.0
   - 选择 "Desktop Runtime" Windows x64 版本
   
2. 运行安装脚本
   ```powershell
   cd D:\web\Phasmophobia
   .\install.ps1
   ```

3. 首次启动游戏以初始化 BepInEx

4. 告知 AI "安装完成"，继续后续开发

### 下一阶段准备
一旦环境配置完成，将立即开始：
- 分析 dump.cs 伪代码
- 搜索玩家限制相关的类和方法
- 定位关键的网络同步逻辑
- 开始 mod 插件开发

## 阶段3完成：代码分析
- ✅ 成功定位玩家限制位置
- ✅ 确认技术架构（Photon PUN + IL2CPP）
- ✅ 找到关键证据：`maxPlayers = 4` 字符串
- ✅ 识别核心类：LobbyController, RoomOptions
- ✅ 生成详细的代码分析报告

## 阶段4完成：Mod 开发
- ✅ 解决 BepInEx metadata v31 兼容问题
  - 旧版 be.697 不支持 Unity 2022.3.40 (metadata v31)
  - 升级到 be.764（支持 metadata v31）
  - 成功部署新版 BepInEx 到游戏目录
- ✅ 创建完整的 C# mod 插件项目
  - `Plugin.cs` - 主插件和 Harmony 补丁
  - `PluginInfo.cs` - 元数据
  - `Phasmophobia5PlayerMod.csproj` - 项目文件
  - `build.ps1` - 自动化构建脚本
  - `README.md` - 完整文档
- ✅ 实现三层补丁策略
  - RoomOptions.MaxPlayers Setter Hook
  - RoomOptions Constructor Hook
  - PhotonNetwork.CreateRoom Hook

## 当前状态
**Mod 代码已完成，等待编译和测试**

### 完成的工作
1. ✅ 环境搭建（BepInEx IL2CPP be.764）
2. ✅ 程序集提取（Il2CppDumper）
3. ✅ 代码分析和定位
4. ✅ Mod 插件开发

### 待完成
1. ⏳ 安装 .NET SDK（用户手动）
2. ⏳ 编译 mod 插件
3. ⏳ 游戏内测试

## 文件清单

### 项目文件
```
D:\web\Phasmophobia\Phasmophobia5PlayerMod\
├── Phasmophobia5PlayerMod.csproj  - 项目配置
├── Plugin.cs                       - 主插件代码
├── PluginInfo.cs                   - 插件元数据
├── build.ps1                       - 构建脚本
└── README.md                       - 完整文档
```

### 部署位置
- **目标**: `D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\`
- **BepInEx**: be.764（已升级，支持 metadata v31）

## 风险提示
- ⚠️ 可能触发反作弊系统
- ⚠️ 可能导致账号封禁
- ⚠️ 游戏更新后 mod 可能失效
- ⚠️ 需要遵守游戏 EULA
