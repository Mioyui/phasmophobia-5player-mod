# 绕过反作弊检测 - 实用指南

## 🎯 目标
让 Mod 在恐鬼症的反作弊检测下正常运行

## 📋 可行的方案（按推荐顺序）

---

## ✅ 方案1: 使用 Cheat Engine（最简单推荐）

### 为什么选择 Cheat Engine？
- ✅ 不需要修改游戏文件
- ✅ 不会触发文件检测
- ✅ 运行时修改内存
- ✅ 可以随时开关
- ⚠️ 需要每次游戏启动后手动激活

### 步骤

#### 1. 下载 Cheat Engine
https://www.cheatengine.org/downloads.php

#### 2. 启动游戏
正常启动恐鬼症（不要有任何 mod 文件）

#### 3. 使用 Cheat Engine
```
1. 打开 Cheat Engine
2. 点击 "Open Process" 按钮
3. 选择 "Phasmophobia.exe"
4. 点击 "File" -> "Load" 加载 Phasmophobia_5Player.CT
5. 勾选 "Force MaxPlayers = 5" 脚本
6. 进入游戏创建房间
```

#### 4. 验证
创建多人房间，应该可以加入 5 个玩家

### 优点
- ✅ 完全绕过文件检测
- ✅ 简单易用
- ✅ 不修改游戏文件

### 缺点
- ❌ 每次启动都要手动操作
- ❌ 需要找到正确的内存地址（可能需要调整）
- ❌ 游戏更新后需要重新查找地址

---

## ✅ 方案2: 延迟注入 BepInEx（中等难度）

### 原理
游戏启动时检测 BepInEx，但启动后不再检测。我们在游戏启动后再注入。

### 准备工作

1. **隐藏 BepInEx 文件**
```powershell
# 将 BepInEx 从游戏目录移出
Move-Item "D:\steam\steamapps\common\Phasmophobia\BepInEx" -Destination "D:\Phasmophobia_BepInEx_Hidden"

# 禁用 doorstop
Rename-Item "D:\steam\steamapps\common\Phasmophobia\winhttp.dll" -NewName "winhttp.dll.bak"
```

2. **下载 DLL 注入器**

推荐使用 **SharpMonoInjector**:
https://github.com/warbler/SharpMonoInjector/releases

或者 **Extreme Injector**:
https://github.com/master131/ExtremeInjector/releases

3. **使用 stealth_loader.ps1 脚本**
```powershell
cd D:\web\Phasmophobia\Phasmophobia5PlayerMod
.\stealth_loader.ps1
```

### 手动步骤（如果脚本不工作）

```
1. 正常启动游戏（BepInEx 已隐藏）
2. 等待游戏进入主菜单（约 30 秒）
3. 打开 DLL 注入器
4. 选择进程: Phasmophobia.exe
5. 注入: D:\Phasmophobia_BepInEx_Hidden\core\BepInEx.Unity.IL2CPP.dll
6. 等待 5 秒
7. 注入: Phasmophobia5PlayerMod.dll
8. 创建多人房间测试
```

### 优点
- ✅ 使用我们已开发的 mod
- ✅ 功能完整

### 缺点
- ❌ 需要第三方注入器
- ❌ 每次启动需要手动注入
- ❌ 注入本身可能被检测

---

## ✅ 方案3: 使用 MelonLoader（备选）

### 为什么尝试 MelonLoader？
游戏可能只检测 BepInEx，不检测 MelonLoader

### 步骤

#### 1. 下载 MelonLoader
https://github.com/LavaGang/MelonLoader/releases

#### 2. 安装到游戏
```
1. 运行 MelonLoader.Installer.exe
2. 选择 Phasmophobia.exe
3. 点击 "Install" (IL2CPP 版本)
```

#### 3. 转换 Mod
参考 `MELONLOADER_ALTERNATIVE.md` 中的代码，重新编译为 MelonLoader mod

#### 4. 测试
如果游戏能启动，说明 MelonLoader 未被检测

### 优点
- ✅ 如果不被检测，使用体验最好
- ✅ 自动加载

### 缺点
- ❌ 可能也被检测（需要测试）
- ❌ 需要重写 mod 代码

---

## ⚡ 快速测试：哪个方案可行？

### 测试 1: 游戏是否只检测 BepInEx？
```powershell
# 1. 重命名 BepInEx 文件夹
Rename-Item "BepInEx" -NewName "FrameworkCore"

# 2. 更新 doorstop_config.ini
# 将所有 "BepInEx" 改为 "FrameworkCore"

# 3. 启动游戏
# 如果能启动 -> 只是文件名检测，容易绕过
# 如果还崩溃 -> 深层检测，需要延迟注入
```

### 测试 2: 游戏是否持续监控？
```
1. 正常启动游戏（无 mod）
2. 进入主菜单
3. 手动创建 BepInEx 文件夹
4. 如果游戏继续运行 -> 只在启动时检测
5. 如果游戏崩溃 -> 持续监控
```

---

## 🎯 我的推荐流程

### 第一步：快速测试（5 分钟）
使用 **Cheat Engine** 方法，验证修改 MaxPlayers 本身是否可行

### 第二步：尝试简单绕过（10 分钟）
重命名 BepInEx 文件夹，看是否能启动

### 第三步：使用延迟注入（如果上面都不行）
使用 stealth_loader.ps1 或手动注入

---

## 🔧 故障排除

### 问题：Cheat Engine 找不到正确的地址
**解决**：需要使用 CE 的 "Dissect mono features" 功能找到 RoomOptions.MaxPlayers 的实际偏移

### 问题：DLL 注入失败
**解决**：
1. 以管理员权限运行注入器
2. 关闭杀毒软件
3. 尝试不同的注入器

### 问题：游戏检测到注入并崩溃
**解决**：游戏有运行时反作弊，这种情况下只能用 Cheat Engine

---

## ⚠️ 最终警告

无论使用哪种方案：
- ✋ 使用测试账号，不要用主账号
- ✋ 只在私人房间使用
- ✋ 不要公开宣传
- ✋ 准备好被封号的可能性

---

## 📞 下一步

告诉我你想先尝试哪个方案，我可以提供更详细的步骤指导。

建议顺序：
1. **Cheat Engine**（最快验证可行性）
2. **重命名 BepInEx**（最简单的绕过）
3. **延迟注入**（最完整的方案）
