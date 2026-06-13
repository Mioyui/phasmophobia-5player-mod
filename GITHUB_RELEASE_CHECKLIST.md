# GitHub 发布清单

## 📋 准备上传到 GitHub 前的检查清单

### 1. 清理项目目录 ✓

确保以下大文件/敏感文件**不会被上传**（已在 `.gitignore` 中）：

- [ ] `tools/dump_output/` - **53MB 的游戏伪代码**（非常重要，不要上传！）
- [ ] `tools/BepInEx_764/` - 下载的 BepInEx 包
- [ ] `bin/` 和 `obj/` - 编译输出
- [ ] 任何个人路径或配置

### 2. 需要上传的文件 ✓

**核心代码**：
- [ ] `Phasmophobia5PlayerMod/Plugin.cs`
- [ ] `Phasmophobia5PlayerMod/PluginInfo.cs`
- [ ] `Phasmophobia5PlayerMod/Phasmophobia5PlayerMod.csproj`
- [ ] `Phasmophobia5PlayerMod/build.ps1`
- [ ] `Phasmophobia5PlayerMod/README.md`

**项目文档**：
- [ ] `README_GITHUB.md` → 重命名为 `README.md`
- [ ] `LICENSE`
- [ ] `CONTRIBUTING.md`
- [ ] `.gitignore`

**辅助文档**（可选）：
- [ ] `DEPLOYMENT_GUIDE.md` - 部署指南
- [ ] `PROJECT_SUMMARY.md` - 项目总结

### 3. 修改配置文件

**在上传前修改 `Phasmophobia5PlayerMod.csproj`**：

将以下硬编码路径改为相对路径或注释：

```xml
<!-- 修改前 -->
<HintPath>D:\steam\steamapps\common\Phasmophobia\BepInEx\core\BepInEx.Core.dll</HintPath>

<!-- 修改后 - 添加注释说明 -->
<HintPath>$(GAME_PATH)\BepInEx\core\BepInEx.Core.dll</HintPath>
<!-- 用户需要设置环境变量 GAME_PATH 或手动修改此路径 -->
```

### 4. 创建 GitHub 仓库

```bash
# 初始化 Git 仓库
cd D:\web\Phasmophobia
git init

# 重命名 README
mv README_GITHUB.md README.md

# 添加文件
git add .gitignore
git add LICENSE
git add CONTRIBUTING.md
git add README.md
git add Phasmophobia5PlayerMod/

# 提交
git commit -m "Initial commit: Phasmophobia 5-Player Mod v1.0.0"

# 连接到 GitHub（替换为你的仓库地址）
git remote add origin https://github.com/你的用户名/Phasmophobia-5Player-Mod.git

# 推送
git branch -M main
git push -u origin main
```

### 5. 创建 Release

在 GitHub 上创建 Release：

1. 进入仓库页面
2. 点击 "Releases" → "Create a new release"
3. 填写信息：
   - **Tag version**: `v1.0.0`
   - **Release title**: `Phasmophobia 5-Player Mod v1.0.0`
   - **Description**: 参考下面的模板

4. 上传编译好的 DLL：
   ```
   Phasmophobia5PlayerMod.dll (从 bin/Release/net6.0/)
   ```

### Release 描述模板

```markdown
## Phasmophobia 5-Player Mod v1.0.0

### ✨ 新功能
- 支持 5 人同时联机游玩
- 自动修改 Photon 房间配置
- 兼容 Unity 2022.3.40 (metadata v31)

### 📋 要求
- Phasmophobia (Steam)
- BepInEx IL2CPP 6.0.0-be.764 或更高
- 所有玩家必须安装相同版本的 mod

### 📥 安装
1. 下载 `Phasmophobia5PlayerMod.dll`
2. 复制到 `BepInEx\plugins\` 目录
3. 启动游戏

详细安装步骤请查看 [README](../README.md)

### ⚠️ 免责声明
- 本 mod 仅供学习研究
- 使用可能违反游戏服务条款
- 可能导致账号封禁
- **建议仅在私人房间使用**

### 🐛 已知问题
- UI 只显示 4 个玩家槽位（第 5 个玩家可以游玩）
- 出生点可能重叠

### 📝 完整更新日志
查看 [CHANGELOG.md](../CHANGELOG.md)
```

### 6. 设置仓库选项

在 GitHub 仓库设置中：

- [ ] 添加描述：`A BepInEx mod for Phasmophobia enabling 5-player co-op`
- [ ] 添加主题（Topics）：
  - `phasmophobia`
  - `bepinex`
  - `mod`
  - `unity`
  - `il2cpp`
  - `csharp`
  - `harmony`
- [ ] 添加 README
- [ ] 添加 LICENSE
- [ ] 启用 Issues
- [ ] 启用 Discussions（可选）

### 7. 最终检查

上传前最后确认：

- [ ] 所有敏感路径已移除或使用环境变量
- [ ] 没有包含游戏文件（dump_output, DummyDll）
- [ ] README 中的链接都正确
- [ ] LICENSE 中的版权信息已填写
- [ ] .gitignore 正常工作

### 8. 可选：添加 CI/CD

创建 `.github/workflows/build.yml` 自动编译：

```yaml
name: Build

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: windows-latest
    
    steps:
    - uses: actions/checkout@v3
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
    
    - name: Restore dependencies
      run: dotnet restore Phasmophobia5PlayerMod/Phasmophobia5PlayerMod.csproj
      
    - name: Build
      run: dotnet build Phasmophobia5PlayerMod/Phasmophobia5PlayerMod.csproj -c Release --no-restore
      
    - name: Upload artifact
      uses: actions/upload-artifact@v3
      with:
        name: Phasmophobia5PlayerMod
        path: Phasmophobia5PlayerMod/bin/Release/net6.0/Phasmophobia5PlayerMod.dll
```

## 🎉 完成！

完成上述步骤后，你的项目就可以公开发布了！

记得在 README 中添加你的联系方式和项目链接。
