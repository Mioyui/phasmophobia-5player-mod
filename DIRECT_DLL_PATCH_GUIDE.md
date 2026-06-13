# 方案：直接修改 GameAssembly.dll 文件

## 🎯 原理

不使用内存补丁，而是**直接修改游戏文件**，将硬编码的 `4` 改为 `5`。

这样：
- ✅ 不需要运行补丁工具
- ✅ 不会触发内存监控
- ✅ 游戏启动就生效
- ⚠️ 游戏更新会覆盖修改

---

## 📋 已知信息

从 Il2CppDumper 分析：
- **CreateRoom RVA**: `0x423AE00`
- **文件偏移**: `0x4239C00`
- **RoomOptions.MaxPlayers 偏移**: `+0x12`

---

## 🔧 步骤1: 备份原文件

```powershell
# 备份 GameAssembly.dll
Copy-Item "D:\steam\steamapps\common\Phasmophobia\GameAssembly.dll" -Destination "D:\steam\steamapps\common\Phasmophobia\GameAssembly.dll.backup"
```

---

## 🔧 步骤2: 下载十六进制编辑器

推荐使用 **HxD**（免费）:
- 下载: https://mh-nexus.de/en/hxd/

或者使用在线编辑器：
- https://hexed.it/

---

## 🔧 步骤3: 查找并修改

### 3.1 打开文件
```
1. 打开 HxD
2. File → Open
3. 选择: D:\steam\steamapps\common\Phasmophobia\GameAssembly.dll
```

### 3.2 跳转到 CreateRoom 函数
```
1. 按 Ctrl+G（跳转）
2. 选择 "Hex" 标签
3. 输入偏移: 4239C00
4. 点击 OK
```

### 3.3 搜索赋值模式

在这个函数附近（前后 500 字节）搜索以下模式之一：

**模式1**: `C6 41 12 04` - mov byte ptr [rcx+12h], 4
**模式2**: `C6 40 12 04` - mov byte ptr [rax+12h], 4
**模式3**: `C6 42 12 04` - mov byte ptr [rdx+12h], 4

```
1. 按 Ctrl+F（搜索）
2. 选择 "Hex-values" 标签
3. 输入: C6 41 12 04
4. 点击 "Search"
```

### 3.4 修改值

找到后：
```
1. 将最后一个字节 04 改为 05
2. 例如: C6 41 12 04 → C6 41 12 05
3. File → Save
```

---

## 🔧 步骤4: 验证修改

### 使用 PowerShell 脚本自动查找和修改

我可以创建一个自动化脚本来完成这个过程。

---

## ⚠️ 如果找不到模式

可能的原因：
1. 赋值方式不是直接的 mov 指令
2. 使用了函数调用或间接赋值
3. 需要 IDA Pro 深度分析

**解决方案**：
- 使用 IDA Pro 打开 GameAssembly.dll
- 运行 Il2CppDumper 脚本恢复符号
- 跳转到 CreateRoom 函数（地址 0x423AE00）
- 查看实际的汇编代码
- 找到 MaxPlayers = 4 的具体实现

---

## 🎯 下一步

你想：

**A. 手动用 HxD 修改**
- 我提供详细步骤
- 你按步骤操作

**B. 我创建自动化补丁脚本**
- 自动搜索和修改
- 一键完成

**C. 使用 IDA Pro 深度分析**
- 找到精确的字节码位置
- 确保修改正确

选哪个？
