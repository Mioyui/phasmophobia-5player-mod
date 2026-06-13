# 恐鬼症五人联机 Mod 开发指南

## 项目状态
🚧 **开发中** - 当前正在配置开发环境

## 项目目标
为恐鬼症（Phasmophobia）游戏制作一个支持五人联机的 mod，突破原版四人限制。

## 游戏信息
- **游戏路径**: `D:\steam\steamapps\common\Phasmophobia`
- **引擎**: Unity IL2CPP
- **主程序**: GameAssembly.dll (106MB)
- **网络服务**: Unity Services + Vivox
- **当前限制**: 最多4人联机

## 技术方案
使用 **BepInEx IL2CPP** 框架进行运行时代码注入和修改。

## 开发环境要求

### 必需软件
1. **.NET 6.0 Desktop Runtime** (Il2CppDumper 需要)
   - 下载地址: https://dotnet.microsoft.com/download/dotnet/6.0
   - 选择 "Desktop Runtime" Windows x64 版本
   - 安装后重启终端

2. **BepInEx IL2CPP** (v6.0.0-pre.2)
   - 已下载到: `D:\web\Phasmophobia\tools\BepInEx`
   - 需要复制到游戏根目录

3. **Il2CppDumper** (v6.7.46)
   - 已下载到: `D:\web\Phasmophobia\tools\Il2CppDumper`
   - 用于提取游戏程序集信息

## 开发步骤

### 阶段1: 环境搭建 ✅
- [x] 下载 BepInEx IL2CPP
- [x] 下载 Il2CppDumper
- [ ] 安装 .NET 6.0 Runtime ⚠️ **需要手动安装**
- [ ] 将 BepInEx 复制到游戏目录
- [ ] 首次运行游戏生成配置文件

### 阶段2: 逆向分析 ⏳
- [ ] 使用 Il2CppDumper 提取游戏程序集
- [ ] 分析玩家管理相关类
- [ ] 定位网络同步逻辑
- [ ] 找到4人限制的代码位置

### 阶段3: Mod 开发 ⏳
- [ ] 创建 BepInEx 插件项目
- [ ] Hook 玩家数量检查方法
- [ ] 扩展玩家数组/列表
- [ ] 修改 UI 显示逻辑

### 阶段4: 测试验证 ⏳
- [ ] 本地测试5人连接
- [ ] 验证网络同步
- [ ] 测试游戏机制

## 当前进度

### ✅ 已完成
- 项目规划和任务分解
- Il2CppDumper 工具准备就绪
- BepInEx 框架下载完成

### 🚧 进行中
- 等待 .NET 6.0 安装
- BepInEx 安装到游戏目录

### ⏳ 待完成
- 游戏程序集提取
- 代码分析和定位
- Mod 插件开发

## 重要提醒

### ⚠️ 风险警告
1. **封号风险**: 修改游戏可能导致账号被封禁
2. **反作弊**: 游戏可能检测到 mod 并阻止运行
3. **兼容性**: 游戏更新后 mod 可能失效
4. **仅限研究**: 建议仅在私人服务器使用

### 📝 法律声明
本项目仅用于学习和研究目的，使用者需自行承担风险。

## 下一步操作

请手动完成以下步骤：

1. **安装 .NET 6.0 Desktop Runtime**
   ```
   访问: https://dotnet.microsoft.com/download/dotnet/6.0
   下载并安装 "Desktop Runtime" Windows x64 版本
   ```

2. **验证安装**
   ```bash
   dotnet --list-runtimes
   ```
   应该看到 `Microsoft.NETCore.App 6.0.x` 或类似版本

3. **继续开发**
   安装完成后，我将继续执行程序集提取和分析步骤。

## 工具路径
- BepInEx: `D:\web\Phasmophobia\tools\BepInEx\`
- Il2CppDumper: `D:\web\Phasmophobia\tools\Il2CppDumper\`
- 输出目录: `D:\web\Phasmophobia\tools\dump_output\`

## 参考资料
- [BepInEx 文档](https://docs.bepinex.dev/)
- [Il2CppDumper GitHub](https://github.com/Perfare/Il2CppDumper)
- [Unity IL2CPP Modding 指南](https://docs.bepinex.dev/master/articles/user_guide/installation/unity_il2cpp.html)
