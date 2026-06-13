# 代码分析报告 - 玩家数量限制定位

**生成时间**: 2026-06-13
**阶段**: 阶段3 - 代码分析

## 🎯 核心发现

### 关键证据
在 `stringliteral.json` 第 83791 行发现确凿的调试日志字符串：

```
PhotonNetwork.CreateRoom(null, new RoomOptions() {maxPlayers = 4}, null);
```

**结论**：游戏使用 **Photon Unity Networking (PUN)** 架构，4人限制是游戏主动通过 `RoomOptions.MaxPlayers = 4` 设置的。

### 网络架构
- **网络框架**: Photon Unity Networking (PUN 2)
- **Photon 原生上限**: 255 人（`GamePropertyKey.MaxPlayers = 255`）
- **游戏限制**: 主动设置为 4 人
- **架构类型**: P2P（房主作为 MasterClient）

这是**极其有利**的情况：Photon 本身支持远超 4 人，限制完全是游戏层面的设置，理论上修改 `MaxPlayers` 即可突破。

## 📋 关键类清单

### 1. RoomOptions (Photon.Realtime)
- **位置**: dump.cs:1286928
- **关键字段**: `public byte MaxPlayers; // 0x12`
- **作用**: 创建房间时设置最大玩家数

### 2. LobbyController (游戏自定义)
- **位置**: dump.cs:185717
- **基类**: MonoBehaviourPunCallbacks
- **关键方法**:
  - `SetUpRoom()` - RVA: 0xA4C610（**核心**：创建房间逻辑）
  - `SetRoomOptions(RoomOptions)` - RVA: 0xA4C490
  - `CreateServer(string)` - RVA: 0xA4AF70
  - `CheckIfSingleplayer()` - RVA: 0xA4AEA0
- **关键字段**: `private RoomOptions ഭടമഠവ഻ഠഝസ; // 0x38`（混淆名，存储房间选项）

### 3. ServerManager (游戏自定义)
- **位置**: dump.cs:191770
- **基类**: MonoBehaviourPunCallbacks
- **作用**: 大厅内玩家卡片管理、踢人、准备状态
- **关键方法**:
  - `KickPlayer(MultiplayerProfile)` - RVA: 0xACAD60
  - `RemovePlayerCard(Player)` - RVA: 0xACC330
- **关键字段**: 
  - `private LobbyDisplay[] allItemDisplays;`（UI 显示数组）
  - `public List<MultiplayerProfile> ഫഹബപഷഞറശള;`（玩家档案列表）

### 4. LobbyManager (游戏自定义)
- **位置**: dump.cs:187228
- **作用**: 服务器列表浏览、过滤、房间显示

### 5. MultiplayerController (游戏自定义)
- **位置**: dump.cs:78266
- **接口**: IConnectionCallbacks, ILobbyCallbacks, IMatchmakingCallbacks

## 🔧 Mod 实现策略

### 主要 Hook 目标

#### 策略A：Hook RoomOptions 设置（推荐）
拦截 `LobbyController.SetUpRoom()` 或直接监控 `RoomOptions.MaxPlayers` 的赋值，
将 4 改为 5。

```csharp
// 伪代码
[HarmonyPatch(typeof(LobbyController), "SetUpRoom")]
[HarmonyPostfix]
static void Postfix(LobbyController __instance) {
    // 通过反射访问 RoomOptions 字段并修改 MaxPlayers
}
```

#### 策略B：直接 Hook RoomOptions 属性
更通用的方法，拦截所有 `MaxPlayers` 的赋值。

### 潜在的额外限制点

需要在测试中验证以下方面是否存在硬编码限制：

1. **UI 玩家卡片** - `ServerManager.allItemDisplays[]` 数组长度
   - 如果是固定4个，可能需要额外处理第5个玩家的显示
   
2. **出生点（Spawn Points）** - 卡车内/地图的玩家出生位置
   - `LobbyController` 中有 `SavePCPlayerPositions()` 和 `SaveVRPlayerPositions()`
   - 需确认是否有足够的出生点容纳5人

3. **玩家档案列表** - `ServerManager.ഫഹബപഷഞറശള` (List<MultiplayerProfile>)
   - List 通常是动态的，应该没问题

4. **任务分配/记分板** - 游戏机制层面

## ⚠️ 重要技术约束

### IL2CPP 混淆问题
- 大量方法名被混淆为乱码（如 `ഭടമഠവ഻ഠഝസ`）
- 这些混淆名在游戏更新后会改变
- **应对策略**：通过稳定的方法（如 `SetUpRoom`、`CreateServer` 这些未混淆的）作为 Hook 锚点，或通过 RoomOptions 类型直接操作

### 反作弊考虑
- 游戏使用 Photon，无明显的 EAC/BattlEye
- 但官方可能有服务器端验证（待测试确认）
- **房主修改足够**：因为房主作为 MasterClient 创建房间

## 📊 可行性评估

| 维度 | 评估 | 说明 |
|------|------|------|
| 技术可行性 | ✅ 高 | Photon 原生支持，仅需改 MaxPlayers |
| 修改复杂度 | 🟡 中 | 主要 Hook 一处，但需处理 UI/出生点 |
| 稳定性风险 | 🟡 中 | IL2CPP 混淆，更新可能失效 |
| 封号风险 | 🟡 中 | P2P 架构，但需测试服务器验证 |

## 🎯 下一步行动

1. ✅ 创建 BepInEx 插件项目结构
2. ✅ 引用 Photon 和 Assembly-CSharp 程序集
3. ✅ 编写 Hook 修改 MaxPlayers = 5
4. ⏳ 测试基础连接（5人能否加入）
5. ⏳ 测试 UI 显示（第5个玩家卡片）
6. ⏳ 测试出生点和游戏机制

## 参考程序集（DummyDll）
所有 Hook 所需的引用程序集已就绪：
- `Assembly-CSharp.dll` (18MB) - 游戏主逻辑
- `PhotonUnityNetworking.dll` - PUN 核心
- `PhotonRealtime.dll` - RoomOptions 定义
- `Photon3Unity3D.dll` - 底层网络
