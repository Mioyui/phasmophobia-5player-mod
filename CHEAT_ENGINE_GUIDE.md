# Cheat Engine 使用指南 - 查找和修改 MaxPlayers

## 方法1: 直接搜索（最简单）

### 步骤1: 首次扫描
```
1. 在 CE 中，"Value Type" 选择 "Byte" (1字节)
2. "Scan Type" 选择 "Exact Value"
3. 在 "Value" 框中输入: 4
4. 点击 "First Scan"
```

会找到很多结果（几千个）

### 步骤2: 触发房间创建
```
1. 在游戏中，进入多人游戏菜单
2. 准备创建房间（但先不要点击创建）
```

### 步骤3: 再次扫描
```
1. 在 CE 中，"Scan Type" 改为 "Unchanged value"
2. 点击 "Next Scan"
```

这会过滤掉变化的值

### 步骤4: 创建房间并扫描
```
1. 在游戏中点击 "Create Room"
2. 在 CE 中，"Scan Type" 改为 "Exact Value"
3. Value 仍然是 4
4. 点击 "Next Scan"
```

### 步骤5: 修改找到的值
```
1. 应该剩下较少的结果（几十个）
2. 全选这些地址（Ctrl+A）
3. 右键 -> "Change value of all selected"
4. 输入: 5
5. 右键 -> "Add selected addresses to the address list"
```

### 步骤6: 锁定值
```
1. 在下方的地址列表中
2. 勾选所有地址前面的复选框（锁定）
3. 这样值会一直保持为 5
```

### 步骤7: 测试
```
1. 退出当前房间
2. 重新创建房间
3. 尝试让第5个玩家加入
```

---

## 方法2: 使用 Mono Dissector（更精确）

如果游戏使用 Mono/.NET 运行时：

### 步骤1: 打开 Mono Features
```
1. 在 CE 菜单栏，点击 "Mono" -> "Activate mono features"
2. 如果成功，会显示 "Mono activated"
```

### 步骤2: 搜索类
```
1. 点击 "Mono" -> "Dissect mono"
2. 在搜索框输入: RoomOptions
3. 找到 "Photon.Realtime.RoomOptions" 类
4. 展开，找到 "MaxPlayers" 字段
5. 记录偏移量（例如: +0x12）
```

### 步骤3: 找到实例
```
1. 点击 "Mono" -> "Enumerate all instances of class"
2. 选择 "RoomOptions"
3. 会列出所有 RoomOptions 对象实例
4. 双击一个实例
```

### 步骤4: 修改值
```
1. 找到 "MaxPlayers" 字段
2. 双击值，改为 5
3. 冻结这个地址
```

---

## 自动化脚本（高级）

如果找到了正确的偏移，可以创建自动脚本。

**我已经创建的 CT 脚本文件**:
`D:\web\Phasmophobia\Phasmophobia5PlayerMod\Phasmophobia_5Player.CT`

**使用方法**:
```
1. 在 CE 中，点击 "File" -> "Load"
2. 选择 Phasmophobia_5Player.CT
3. 勾选脚本激活
```

**但是**：这个脚本需要调整偏移量才能工作。

---

## 🎯 推荐流程

**先试方法1（直接搜索）**，这是最通用的方法。

**如果方法1找到太多结果，试方法2（Mono Dissector）**。

---

## 💡 技巧

1. **搜索时机很重要**：在准备创建房间时搜索，创建后再次扫描
2. **值是 4**：RoomOptions.MaxPlayers 默认是 4
3. **锁定很重要**：改为 5 后要锁定，否则游戏会改回去
4. **所有实例都改**：可能有多个 RoomOptions 对象，全部改为 5

---

**你安装好 Cheat Engine 了吗？我们一步步来！**
