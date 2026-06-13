# IDA Pro + Il2CppDumper 深度分析指南

## 🎯 目标
使用 IDA Pro 深度还原游戏逻辑，找到：
1. CreateRoom 函数的精确汇编代码
2. MaxPlayers 赋值的具体指令
3. 反作弊检测机制
4. 绕过反作弊的方法

---

## 📋 准备工作

### 需要的工具
1. **IDA Pro 7.x+**（或 IDA Free）
   - 下载: https://hex-rays.com/ida-free/
   
2. **Il2CppDumper 输出**（已有）
   - 位置: `D:\web\Phasmophobia\tools\dump_output\`

### 需要的文件
- `GameAssembly.dll`: `D:\steam\steamapps\common\Phasmophobia\GameAssembly.dll`
- `script.json`: `D:\web\Phasmophobia\tools\dump_output\script.json`
- `ida_py3.py`: `D:\web\Phasmophobia\tools\Il2CppDumper\ida_py3.py`

---

## 🔧 步骤1: 在 IDA 中加载 GameAssembly.dll

```
1. 启动 IDA Pro
2. File → Open
3. 选择: D:\steam\steamapps\common\Phasmophobia\GameAssembly.dll
4. 格式选择: Portable executable for AMD64 (PE)
5. 点击 OK，等待自动分析完成（可能需要 5-10 分钟）
```

**注意**：等待底部状态栏显示 "Idle"（空闲）才表示分析完成。

---

## 🔧 步骤2: 运行 Il2CppDumper IDA 脚本

### 2.1 加载脚本

```
1. 在 IDA 菜单栏，点击 File → Script file...
2. 选择: D:\web\Phasmophobia\tools\Il2CppDumper\ida_py3.py
3. 等待提示输入 script.json 路径
4. 输入: D:\web\Phasmophobia\tools\dump_output\script.json
5. 点击 OK
```

### 2.2 等待符号恢复

脚本会自动：
- 恢复所有函数名（从混淆的名字改为真实名字）
- 添加类型信息
- 标记字符串引用
- 重建类结构

**这个过程可能需要 10-30 分钟**，耐心等待。

---

## 🔧 步骤3: 查找 CreateRoom 函数

符号恢复完成后：

```
1. 按 Shift+F12 打开 Functions 窗口
2. 搜索: PhotonNetwork$$CreateRoom
3. 双击进入函数
```

你会看到类似：
```
PhotonNetwork$$CreateRoom(string roomName, RoomOptions roomOptions, TypedLobby typedLobby, string[] expectedUsers)
```

---

## 🔧 步骤4: 分析 CreateRoom 汇编代码

### 4.1 查看反汇编

在函数内，按 **Space** 切换到图形视图，你会看到函数的控制流图。

### 4.2 查找 MaxPlayers 赋值

在反汇编中搜索（Ctrl+F）：
- 搜索立即数: `4`
- 搜索偏移: `12h` 或 `18`（十进制）

### 4.3 识别关键指令

找到类似这样的指令：
```assembly
mov     byte ptr [rcx+12h], 4    ; RoomOptions.MaxPlayers = 4
```

或者：
```assembly
mov     al, 4
mov     [rcx+12h], al
```

**记录**：
- 指令地址: `0x18??????`
- 完整字节码: 右键 → Copy → Opcode bytes
- 例如: `C6 41 12 04`

---

## 🔧 步骤5: 查找反作弊机制

### 5.1 搜索可疑函数

在 Functions 窗口搜索：
- `AntiCheat`
- `Integrity`
- `Check`
- `Verify`
- `Validate`

### 5.2 分析内存监控

查找可能监控内存的函数：
- `VirtualProtect`
- `ReadProcessMemory`
- `CRC32` / `MD5` / `SHA`（完整性检查）

### 5.3 识别崩溃触发点

反作弊检测到异常后，通常会：
- 调用 `ExitProcess`
- 调用 `TerminateProcess`
- 触发异常 `throw` / `RaiseException`

在这些函数上下断点，看是谁调用的。

---

## 🔧 步骤6: 生成补丁方案

找到关键信息后，有几种方案：

### 方案A: 简单补丁
直接修改 `GameAssembly.dll` 文件：
```
地址: 0x??????
原始: C6 41 12 04   (mov byte ptr [rcx+12h], 4)
修改: C6 41 12 05   (mov byte ptr [rcx+12h], 5)
```

使用十六进制编辑器（HxD）修改：
1. 打开 GameAssembly.dll
2. 跳转到文件偏移（RVA 转换为文件偏移）
3. 修改 `04` 为 `05`
4. 保存

### 方案B: NOP 掉反作弊
如果找到了反作弊检查函数：
```
地址: 0x??????
原始: E8 XX XX XX XX   (call AntiCheat_Check)
修改: 90 90 90 90 90   (nop nop nop nop nop)
```

### 方案C: Hook 绕过
编写 DLL Hook，在函数入口就返回：
```cpp
// Hook AntiCheat_Check
// 让它直接返回 true（检查通过）
```

---

## 📊 你需要提供的信息

完成分析后，告诉我：

### 1. CreateRoom 函数信息
```
函数名: PhotonNetwork$$CreateRoom
RVA: 0x???????
文件偏移: 0x???????
```

### 2. MaxPlayers 赋值指令
```
地址 (RVA): 0x???????
地址 (文件偏移): 0x???????
指令: mov byte ptr [rcx+12h], 4
字节码: C6 41 12 04
```

### 3. 反作弊函数（如果找到）
```
函数名: ?
RVA: 0x???????
调用位置: ?
检查内容: ?
```

---

## 💡 提示

### 如果你不熟悉 IDA
1. **查看教程**: https://www.hex-rays.com/products/ida/support/tutorials/
2. **基本操作**:
   - `Space`: 切换文本/图形视图
   - `X`: 查看交叉引用（谁调用了这个函数）
   - `G`: 跳转到地址
   - `N`: 重命名
   - `/`: 添加注释

### 如果找不到函数
可能是脚本没有完全恢复符号。手动搜索：
1. 在 Strings 窗口搜索 "CreateRoom"
2. 查看哪些函数引用了这个字符串
3. 那就是 CreateRoom 函数

### RVA 转文件偏移
IDA 中显示的是 RVA（相对虚拟地址），需要转换：
```
文件偏移 = RVA - 0x1000
```
例如: RVA `0x423E5D0` → 文件偏移 `0x423D5D0`

---

## 🎯 最终目标

找到这些信息后，我们可以：
1. 创建**精确的内存补丁**（不会崩溃）
2. 绕过反作弊检测
3. 或者直接修改 DLL 文件

**开始分析吧！有任何问题随时告诉我！**
