# Contributing to Phasmophobia 5-Player Mod

感谢你对本项目的关注！欢迎贡献代码、报告问题或提出建议。

Thank you for your interest! Contributions, bug reports, and suggestions are welcome.

## 🐛 报告问题 / Reporting Issues

提交 Issue 时，请提供以下信息：

**必需信息 / Required Information**:
- 游戏版本 / Game version
- BepInEx 版本 / BepInEx version
- Mod 版本 / Mod version
- 完整的日志文件 / Full log file (`BepInEx\LogOutput.log`)
- 复现步骤 / Steps to reproduce

**可选信息 / Optional**:
- 截图或录屏 / Screenshots or video
- 其他安装的 mod / Other installed mods

## 💻 贡献代码 / Code Contributions

### 开发环境设置 / Development Setup

1. Fork 本仓库
2. 克隆你的 fork
   ```bash
   git clone https://github.com/你的用户名/Phasmophobia-5Player-Mod.git
   ```
3. 安装 .NET 8.0 SDK
4. 提取游戏程序集（使用 Il2CppDumper）
5. 编译项目
   ```bash
   cd Phasmophobia5PlayerMod
   dotnet build
   ```

### 提交 Pull Request

1. 创建新分支
   ```bash
   git checkout -b feature/your-feature-name
   ```
2. 进行修改并提交
   ```bash
   git commit -m "描述你的修改"
   ```
3. 推送到你的 fork
   ```bash
   git push origin feature/your-feature-name
   ```
4. 在 GitHub 上创建 Pull Request

### 代码规范 / Code Style

- 使用 C# 标准命名约定
- 添加必要的注释（中文或英文）
- 保持代码简洁易读
- 在 PR 中描述你的修改

## 📝 文档贡献 / Documentation

欢迎改进文档：
- 修复拼写或语法错误
- 添加使用示例
- 改进故障排除指南
- 翻译文档

## 🚫 不接受的贡献 / What We Don't Accept

- 绕过游戏反作弊系统的代码
- 用于作弊或破坏游戏体验的功能
- 违反 GitHub 使用条款的内容

## ⚖️ 许可协议 / License

提交贡献即表示你同意你的代码以 MIT 许可证发布。

## 📞 联系方式 / Contact

- GitHub Issues: [提交 Issue](../../issues)
- Discussions: [参与讨论](../../discussions)

感谢你的贡献！🎉
