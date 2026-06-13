# 快速开始 - 5 分钟安装补丁

## 📥 下载文件

从 [Releases](../../releases) 下载：
- `patch_dll_fast.ps1` - 补丁脚本

或直接从仓库下载此文件。

---

## 🚀 安装步骤

### 1. 找到游戏目录

默认路径：
```
C:\Program Files (x86)\Steam\steamapps\common\Phasmophobia
或
D:\steam\steamapps\common\Phasmophobia
```

### 2. 运行补丁脚本

**方法A**：右键脚本，选择 "以 PowerShell 运行"

**方法B**：打开 PowerShell，执行：
```powershell
# 进入脚本所在目录
cd "脚本下载位置"

# 如果是第一次运行 PowerShell 脚本，需要设置执行策略
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# 运行脚本（默认路径）
.\patch_dll_fast.ps1

# 或指定游戏路径
.\patch_dll_fast.ps1 -GamePath "你的游戏路径"
```

### 3. 等待完成

脚本会显示：
```
[OK] 0x8FD249: 04 → 05
[OK] 0x8FDE49: 04 → 05
...
SUCCESS!
Patched 10 locations
```

### 4. 启动游戏

直接启动游戏，创建房间，邀请朋友加入！

---

## ✅ 验证安装

1. 启动游戏
2. 创建多人房间
3. 让 5 个玩家尝试加入
4. 如果都能加入，说明成功！

---

## ⚠️ 重要提醒

1. **所有玩家都需要安装补丁**
2. **游戏更新后需要重新打补丁**
3. **仅建议在私人房间使用**

---

## 🔄 卸载/恢复

### 方法1: 使用备份文件

打补丁时会自动创建 `GameAssembly.dll.backup`，恢复它：

```powershell
Copy-Item "GameAssembly.dll.backup" -Destination "GameAssembly.dll" -Force
```

### 方法2: Steam 验证完整性

```
1. 打开 Steam
2. 右键恐鬼症 → 属性
3. 本地文件 → 验证游戏文件完整性
```

---

## 🐛 遇到问题？

- **游戏无法启动**: 恢复备份或验证完整性
- **第5人无法加入**: 确保所有人都安装了补丁
- **其他问题**: 查看 [INSTALLATION_GUIDE.md](INSTALLATION_GUIDE.md)

---

**就这么简单！享受五人联机的乐趣吧！** 🎉
