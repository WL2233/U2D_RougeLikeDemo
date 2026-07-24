# U2D_RougeLikeDemo — Agent 指引

Unity **2021.3.32f1** 的 2D 像素 Roguelike Demo：程序生成房间、A* 寻路敌人、ScriptableObject Buff、多场景切换。

## 不要改

- `Assets/Script/AstarPathfindingProject/**`（第三方 A*）
- `Assets/Plugins/Demigiant/**`（DOTween）

游戏逻辑只动 `Assets/Script/` 下其余目录，以及 `Prefab` / `Scenes` / `Animation` 等游戏资产。

## 目录速查

| 路径 | 职责 |
|------|------|
| `Assets/Script/Player/` | 玩家主控、动画事件、世界血条 |
| `Assets/Script/Enemy/` | 地面敌人 |
| `Assets/Script/StateMachine/` | `IState` + Player / Enemy / Enemy_Fly FSM |
| `Assets/Script/Room/` | 房间生成、门、相机、刷怪/刷物 |
| `Assets/Script/BuffAndItem/` | Buff SO、宝箱、传送门、箭矢 |
| `Assets/Script/PickUp/` | 金币 / 药水 |
| `Assets/Script/UI/` | HUD、场景加载、登录 |
| `Assets/Script/Input/` | Input System 生成代码 + `PlayerInput` SO |
| `Assets/Scenes/` | Login → Main → Boss1 等 |

## 架构约定

- **角色**：`Character` 基类（血量 / 受伤 / 无敌 / UnityEvent）→ `Player` / `Enemy` / `EnemyFly`
- **状态机**：`Dictionary<StateType, IState>` + `TransitionState()`；新行为加状态类，不要在 `Update` 堆 if
- **单例**：`GameManager` / `UIManager` / `SceneLoader` / `CameraController` / `ItemGenerator`（`instance` + 部分 `DontDestroyOnLoad`）
- **Buff**：继承 `Buff`（ScriptableObject），`[CreateAssetMenu]`，在 `BuffAndItem/Buff/` 建 `.asset`
- **输入**：改 `Assets/Settings/Input Actions.inputactions` 后重新生成；逻辑写在 `PlayerInput.cs`
- **动画回调**：子物体 `*AnimationTrigger` + Animator 事件 / `StateMachineBehaviour`
- **切场景**：`SceneLoader.TransitionCoroutine` + `ScreenFade` + `GameManager` Save/Load
- **寻路**：敌人用 A* `Seeker`（Prefab `A_.prefab`），不要手写寻路替代
- **动效**：已有 `DG.Tweening` 先例（拾取、淡入淡出、飘字）

## 流程

```
Login → Main（RoomGenerator）→ 清房 / 拾取 → 终点宝箱 → Buff 三选一 → 传送门 → 下一关
```

## 代码风格

- 游戏代码基本无 namespace；中文注释与 `[Header]`
- 字段 camelCase + `[SerializeField]`；组件在 `Awake` 缓存
- 保留现有拼写笔误（`RomdonBuffButton`、`PortalContoller`、`currrentHealth` 等），除非任务明确要求重命名
- UI 混用 Legacy Text 与 TextMeshProUGUI；物理用 2D
- 常用 Tag：`Player` / `Enemy` / `Collect` / `Item` / `Barrier` / `Wall`

## 依赖（Package）

Input System、2D Feature、TMP、uGUI；Cinemachine 已装但游戏脚本未用。
