# MicroShift

一款 2D 平台解谜游戏，核心是**「体型变换」**与**「昼夜时空切换」**两个互相咬合的机制。
程序与演出均由xiaoyaojlqaq完成，美术及关卡设计由AquaZ1029完成。

- Unity **2022.3 LTS** · URP 2D · Input System · Cinemachine · Timeline · Localization · Shader Graph
- 12 个场景 / 39 个自研脚本 / 17 个预制体 / 约 2700 行 C#
- 完整闭环：主菜单 → 设置 → 游戏 → 暂停 → 死亡重生 → 分支对话 → 任务 → 结局

---

## 演示

<!--
  视频放这里：在 GitHub 网页的编辑器里把这个 README 打开，
  把 mp4 直接拖进编辑框，会得到一条 https://github.com/user-attachments/assets/xxxx 的链接。
  把那条链接单独粘在下面这行（前后要空行），README 里就会渲染成播放器。
  免费账号单个视频上限 10 MB，建议 720p / 20 秒内 / 无声，转成 mp4（H.264）。

  https://github.com/user-attachments/assets/替换成你的链接
-->

> 演示视频待补充。

---

## 玩法

### 机制一：体型变换

按住设定键后角色缩小，松开还原。缩小时能钻过原本过不去的窄缝，但同时移速与跳跃力一起下降——**通过能力和机动性是此消彼长的**，所以"什么时候该小、什么时候该大"构成了谜题的第一层。

持续时间有上限，HUD 上有一条倒计时条，用完会强制还原。这意味着玩家不能靠在缩小状态里磨时间过关。

### 机制二：昼夜时空切换

同一个地形，白天与夜晚是两套不同的场景。夜晚 NPC 入睡后，某些白天被封死的通道会打开、某些平台会位移。

切换需要同时满足五个条件（见下文技术实现），其中任何一条不成立就切不了，UI 会给出对应的提示——这是为了防止玩家在错误时机切换把关卡逻辑搞坏。

### 操作

| 按键 | 行为 |
|---|---|
| `A` / `D` | 左右移动 |
| `Space` | 跳跃（支持按住蓄力，长按跳得更高） |
| `Left Shift` | 按住进行体型变换 |
| `Left Ctrl` | 触发时空切换（需满足前置条件） |
| `E` | 与 NPC 对话 / 交互 |
| `Esc` | 暂停 |

---

## 技术实现

### 1. 角色控制：输入时序与物理结算分离

`Assets/Scripts/Player/PlayerControl.cs`

- 移动与跳跃都在 `FixedUpdate` 中结算：水平方向直接对 `body.velocity` 赋值，跳跃用 `AddForce(Impulse)`。`Update` 只负责采集输入并写入 `pendingMovement` / `jumpRequested` 两个意图变量，**输入采集与物理结算彻底分离**，不同帧率下手感一致。
- 跳跃接的是 Input System 的 **Tap / Hold 双交互**：短按触发小跳，长按把按压时长映射为跳跃力并 `Clamp` 到上限。判定在 `FixedUpdate` 里用 `isInGround` + `jumpRequested` 做缓冲，落地瞬间能吃到上一帧按下的跳跃输入，不会出现"明明按了却没跳"。
- 朝向用 `Mathf.Sign(initialScale.x)` 从初始缩放里读出并翻转 `localScale.x`，不额外维护一个方向枚举。

### 2. 体型变换：视觉缩放与数值系数分开

```csharp
[SerializeField, Range(0.01f, 2f)] private float bodyShapeShiftScale = 0.5f;     // 视觉
[SerializeField, Range(0.01f, 2f)] private float bodyShapeNumShiftScale = 0.5f;  // 数值
```

两个参数分开暴露，是因为"看起来小了多少"和"跑得慢了多少"在关卡设计上是两件事，需要独立调：

```csharp
body.velocity = new Vector2(pendingMovement.x * runSpeed * currBodyShapeNumShiftScale, body.velocity.y);
body.AddForce(Vector2.up * currJumpForce * currBodyShapeNumShiftScale, ForceMode2D.Impulse);
```

- `currBodyShapeNumShiftScale` 是运行时插值值，在 `BodyShapeShiftUpdated()` 里向目标值逼近，所以变身是平滑的，不是瞬间跳变。
- 计时：`maxShapeShiftTime` 与 `currShapeShiftTime` 双值，`ShapeShiftTimeReStore()` 每帧恢复，HUD 上的 `shapeShiftTimeBar` 直接读当前比例。

### 3. 时空切换：五个状态位的门控

```csharp
canTimeSpaceShift =
    isAcceptTask
    && !(TimeSpaceShiftShaderControl.instance.playable.state == PlayState.Playing)
    && !WorldTime.isDaytime
    && shiftScene != 0
    && NPCControl.IsSleep
    || isFinshTask;
```

拆开看，缺一不可：

| 条件 | 作用 |
|---|---|
| `isAcceptTask` | 必须先接下相关任务，否则切换没有叙事动机 |
| 转场动画未在播放 | 防止切换动画期间重复触发，导致场景叠加 |
| `!WorldTime.isDaytime` | 只能在夜晚切换 |
| `shiftScene != 0` | 当前场景有对应的另一时空场景（用 0 作"无"的哨兵值） |
| `NPCControl.IsSleep` | NPC 必须已经入睡 |

条件不满足时 `ShiftTipCanvas` 不激活，玩家能明确知道"现在不能切"，而不是按了没反应。任务完成后 `isFinshTask` 直接放行，不再限制。

### 4. 转场演出：Timeline + 全屏材质的进度参数

`Assets/Scripts/Others/TimeSpaceShiftShaderControl.cs`

- `PlayableDirector` 播放 Timeline 控制整体节奏，脚本同时把 `shaderProcess` 从 0 逐帧推到 `maxShaderProcess`，写进全屏 `RawImage` 材质的 `_process` 参数——**Timeline 负责时间轴，材质负责画面**，两者解耦。
- 转场画面来自 `RenderTexture` 采样，预渲染了三档：`1920×1080`、`2560×1440`、`2560×1600`。数组下标由设置界面决定：

```csharp
NemuManager.instance.SetResolutionAction += (resolution) => {
    switch (resolution) {
        case Resolution.R1920_1080: SetRenderTX(0); break;
        case Resolution.R2560_1440: SetRenderTX(1); break;
        case Resolution.R2560_1600: SetRenderTX(2); break;
    }
};
```

  玩家在设置里改分辨率，转场用的 RenderTexture 跟着换，不会出现"1080p 的转场画面被拉到 2K 屏幕上糊掉"。
- 相机用 Cinemachine，正交尺寸在两个时空之间从 `4.1` 过渡到 `7`，实现视野拉远的效果。

### 5. 对话与任务：Localization 表 + 键名约定

`Assets/Scripts/Manager/DialogueManager.cs`

- 所有文案存在 Unity Localization 的 `StringTable` 里，用一套键名约定驱动分支，不写死在脚本中：

  ```
  player{i}    主角第 i 句
  npc{i}       NPC 第 i 句
  choose{i}    第 i 个选项
  good{i}      选对分支的回复
  bad{i}       选错分支的回复
  ```

  新增一段对话只需在表里加行，代码不用改。打字机效果用 DOTween 的 `DOText` 逐字显示，速度可调。
- 对话状态本身也是 NPC 状态机里的一个状态，进入对话时 `NPCDialogueState` 接管，NPC 停止巡逻、面向玩家。

### 6. NPC 状态机：接口 + 字典，四态

`Assets/Scripts/NPC/`

```csharp
public interface INPCState {
    void OnEnter();
    void OnUpdate();
    void OnExit();
}
```

`NPCControl` 用 `Dictionary` 注册 `Idle` / `Run` / `Dialogue` / `GoToSleep` 四个状态：

- **Idle**：原地停留，随机时长后转 Run
- **Run**：在 `runRange` 区间内往返巡逻（不是寻路，就是两个边界点之间的往复）
- **Dialogue**：被玩家交互时进入，锁定移动
- **GoToSleep**：入夜后自动走回床边并进入睡眠，把 `IsSleep` 置真，为时空切换开门

`AllNPCInfor` 集中管理所有 NPC 的配置数据，避免每个预制体上散落一堆散字段。

### 7. 全局服务：单例只做事件转发

- `InputManager`：把 Input System 的 `InputAction` 回调统一转成 C# 事件（`BodyShapeShiftPerformed` / `Time_spaceShiftPerformed` 等），`PlayerControl` 在 `OnEnable` 订阅、`OnDisable` 退订。**没有任何模块直接引用 Input System**。
- `WorldTime`：昼夜状态源，通过事件广播给 NPC、灯光（Light2D 的强度与色温随时间曲线变化）与门控逻辑。
- `AudioManager`：AudioMixer 分组管理 BGM 与 SFX，`NemuManager` 统一管设置项（音量、分辨率、全屏）。
- `CameraShakeManager`、`DeathCanvas`、`PauseCanvas`、`CurrActionCanvas` 各自独立，互不直接引用。

---

## 目录结构

```
Assets/
├─ Scripts/
│  ├─ Player/          PlayerControl、PlayerJump、PlayerTrigger
│  ├─ NPC/             INPCState + 四个状态类 + NPCControl + AllNPCInfor
│  ├─ Manager/         InputManager、DialogueManager、AudioManager、
│  │                   NemuManager（设置）、WorldTime、PauseCanvas、DeathCanvas
│  ├─ Others/          TimeSpaceShiftShaderControl、Door、Prop、SceneShadow、TextReplace
│  ├─ SceneObject/     Trap 等场景机关
│  └─ Button/          UI 按钮动效
├─ Scenes/             StartScene、MainScene、Scene1–5、NPCRoomScene1–5（共 12 个）
├─ ShaderGraphs/       PlayerShader、LeafShader、RunShader、ShadowShader、TimeSpaceShift
├─ TimeLine/           过场与演出 Timeline
├─ Language/           Localization StringTable（对话与 UI 文案）
├─ Animations/ Prefabs/ Materials/ Audios/ Arts/ Tiles/ TilePalettes/
```

---

## 如何运行

1. Unity Hub 安装 **2022.3 LTS**（项目基于 2022.3.62f3c1）
2. 打开仓库根目录，等待资源导入
3. 打开 `Assets/Scenes/StartScene.unity`
4. 进入 Play 模式

> 项目使用 Unity Localization 包，首次打开若报 StringTable 缺失，在 `Window → Asset Management → Localization` 里确认 Table Collection 已加载。

---

## 已知限制

- NPC 巡逻是区间内往返，没有接入寻路系统，复杂地形需要手动调 `runRange`。
- 中文文案目前只在 StringTable 里做了一套，多语言只验证过结构，没有实际翻译。
- 转场用的三档 RenderTexture 是写死的枚举，新增分辨率要改 switch。
- 工程内带了 A* Pathfinding Project 插件包，但当前版本未实际使用（NPC 巡逻不依赖它）。

---

## 后续计划

- [ ] 把 `runRange` 往返换成真正的事件驱动寻路，支持跨房间巡逻
- [ ] 补多语言翻译
- [ ] 拆分 `PlayerControl`，把体型变换与时空切换各自抽成独立组件
- [ ] 加一个关卡编辑器工具，可视化配置门控条件
