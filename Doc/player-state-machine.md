# 玩家状态机设计

> Reverie in Rain · 玩家控制、运动与行为
> 对应代码：`Assets/Scripts/Game/Player/`

玩家状态机采用**正交分层**结构：控制、运动、行为是三个独立状态机，各自维护一条激活路径，由 `PlayerController` 按固定顺序驱动。空中出招时，运动层可以从上升切到下落，行为层继续推进攻击时间轴；攻击结束只需让行为层回到 `None`，不需要成对维护「空中攻击」「落地攻击」这类组合状态。

## 1. 总体结构

```text
PlayerController
├─ ControlStateMachine        控制层：Normal / Hurt / Busy / Dead
├─ LocomotionStateMachine     运动层：Grounded / Airborne / Climb（占位）
├─ ActionStateMachine         行为层：None / Combat / Dash / Slide
├─ PlayerInput                输入视图（受控制层开关约束）
├─ InputBuffer                带时间戳的离散输入缓冲
├─ PlayerMotor                速度通道：水平 / 垂直 / 外力
├─ PlayerAnimationDriver      动画仲裁：控制 > 行为 > 运动
└─ PlayerRequestArbiter       同帧控制请求仲裁
```

* **控制层**决定玩家是否有操作权限以及是否处于无敌。进入 `Hurt` / `Busy` / `Dead` 后屏蔽主动输入，并强制终止行为层动作；运动层继续处理重力、碰撞与落地。
* **运动层**决定玩家在哪里、以什么基础方式移动：地面（站立 / 奔跑 / 疾跑 / 下蹲 / 落地）与空中（上升 / 顶点过渡 / 下落）。运动层不直接切换行为层。
* **行为层**决定当前正在执行的主动动作：攻击、冲刺、滑铲。进入条件从运动层查询，动作结束后回到 `None`。
* **服务对象**通过 `PlayerContext` 黑板共享，状态只依赖上下文，不直接持有 `PlayerController`。

## 2. 每帧驱动顺序

`PlayerController.Update` 固定按以下顺序执行：

1. `Control.Update()`：推进控制层状态机。
2. `Control.TickInvincibility(dt)`：推进无敌计时。
3. `Arbiter.Process()`：结算同帧提交的控制请求（死亡 / 受击 / 受控）。
4. `Input.Enabled = Control.InputEnabled`：控制层决定输入权限。
5. `Input.Sample()`：采样输入快照，记录离散按键到 `InputBuffer`。
6. `Locomotion.Update()`：更新运动层状态与基础动画提交。
7. `Action.Update()`：更新行为层状态与行为动画提交。
8. `Motor.Tick(dt)`：施加重力，合并速度通道并写入 `Rigidbody2D.linearVelocity`。
9. `Animation.Tick()`：按动画优先级切换 Animator 状态。

物理落地信息由 `PlayerController` 的碰撞回调写入 `PlayerContext.Grounded`：碰撞接触法线 `normal.y > 0.3` 视为脚下接触；离开碰撞时清零。`Rigidbody2D` 使用离散检测，重力由 `PlayerMotor` 驱动（`gravityScale = 0`）。

## 3. 目录结构

```text
Assets/Scripts/Game/Player/
├─ PlayerController.cs          入口组件：构建上下文、驱动帧流程、落地碰撞、外部请求接口
├─ PlayerConfig.cs              玩家配置 ScriptableObject
├─ PlayerAnim.cs                Animator 状态名常量
├─ Core/
│   ├─ PlayerContext.cs         黑板：组件、服务、三域状态机、跨域共享状态
│   ├─ PlayerInput.cs           输入视图与输入缓冲采样
│   ├─ InputBuffer.cs           带时间戳的离散按键缓冲
│   ├─ PlayerMotor.cs           水平 / 垂直 / 外力速度通道
│   ├─ PlayerAnimationDriver.cs 动画分层仲裁
│   └─ PlayerRequestArbiter.cs  控制请求仲裁
├─ Control/
│   ├─ ControlStateMachine.cs
│   ├─ ControlStateBase.cs
│   ├─ ControlStateId.cs
│   ├─ NormalState.cs
│   ├─ HurtState.cs
│   ├─ BusyState.cs
│   └─ DeadState.cs
├─ Locomotion/
│   ├─ LocomotionStateMachine.cs
│   ├─ LocomotionStateBase.cs
│   ├─ LocomotionStateId.cs     包含 JumpEntry / LandKind
│   ├─ GroundedState.cs         内部子阶段：Idle / Run / Sprint / Crouch / Landing
│   └─ AirborneState.cs         内部阶段：Rise / ApexFall / Fall
├─ Action/
│   ├─ ActionStateMachine.cs
│   ├─ ActionStateBase.cs
│   ├─ ActionStateId.cs
│   ├─ ActionNoneState.cs
│   ├─ CombatState.cs
│   ├─ DashState.cs
│   └─ SlideState.cs
└─ Combat/
    ├─ AttackDefinition.cs      招式配置
    ├─ AttackRunner.cs          招式时间轴与派生
    └─ AttackTable.cs           招式资源入口
```

## 4. 控制层

状态枚举：`ControlStateId` = `Normal` / `Hurt` / `Busy` / `Dead`。

|状态|进入条件|行为|退出|
|-|-|-|-|
|`Normal`|启动、受击计时结束、结束受控|`InputEnabled = true`|控制请求改变状态|
|`Hurt`|`TakeHit(knockback)` 且不在无敌|授予无敌时间、强制终止行为层、写入并按硬直时间衰减击退外力|硬直时间结束回 `Normal`|
|`Busy`|`EnterBusy()`（坐火休息、开宝箱、过场动画等外部流程）|强制终止行为层、屏蔽输入|外部调用 `ExitBusy()` 后回 `Normal`|
|`Dead`|`Kill()`|强制终止行为层、清除外力、屏蔽输入|终态，不再接受其他请求|

* `ControlStateMachine.InputEnabled` 仅在 `Normal` 时为 `true`。
* `ControlStateMachine.IsInvincible` 由 `GrantInvincibility(seconds)` 设置，已有更长无敌时间时保持不变。
* `PlayerController` 对外提供 `TakeHit(Vector2 knockback)`、`EnterBusy()`、`ExitBusy()`、`Kill()`，进入类请求通过 `PlayerRequestArbiter` 提交。
* 控制请求优先级：`Death(0) > Hurt(1) > Busy(2)`。同一帧内高优先级请求覆盖低优先级请求；`Dead` 状态忽略后续请求；无敌期间忽略 `Hurt`。
* 控制层当前不提交动画；后续补充受击 / 受控 / 死亡动画片段后，可通过 `PlayerAnimationDriver.SetControl(name)` 接入并清除。

## 5. 运动层

状态枚举：`LocomotionStateId` = `Grounded` / `Airborne` / `Climb`（占位，未实现）。

### 5.1 Grounded（地面）

地面状态内部维护子阶段 `Idle` / `Run` / `Sprint` / `Crouch` / `Landing`，不拆成独立 FSM 状态。

* 每帧固定 `Motor.SetVertical(0)`、`GravityEnabled = false`；若 `Context.Grounded == false`，立即调用 `EnterAir(JumpEntry.Fall)` 进入空中下落。
* 水平移动：
  * 无方向输入 → `Idle`；
  * 有方向输入且未按疾跑 → `Run`（`Move.RunSpeed`）；
  * 有方向输入且按住疾跑 → `Sprint`（`Move.SprintSpeed`）。
  * `Idle → Run` 使用起跑过渡 `RunStart`（`Move.RunStartTime` 内从 0 加速到 `RunSpeed`）。
  * `Run → Idle` 使用 `RunStop`（`RunStopTime` 内从当前速度减速到 0），`Sprint → Idle` 使用 `SprintStop`（`SprintStopTime` 内减速到 0）；停步动画倍率为 `StopRunAnimSpeed`，过渡时长按倍率换算。`Sprint → Run` 或 `Run → Sprint` 直接切动画。
* 下蹲（`Crouch`）：无方向输入且按住下蹲键进入。进入阶段播放下蹲动画，时长 `Crouch.EnterTime`；保持阶段循环 `CrouchHold`；松开下蹲键进入起身阶段，时长 `Crouch.ExitTime`，结束后回到地面常规流程。下蹲期间水平速度固定为 0。
* 起跳：仅在行为层空闲（`Action.IsNone`）且按下跳跃键时允许。疾跑子阶段按 `JumpEntry.Sprint` 起跳，其余按 `JumpEntry.Ground` 起跳，并调用 `EnterAir`。
* 落地（`Landing`）：由 `AirborneState` 通过 `EnterGround(LandKind)` 进入，锁输入并按 `LandKind` 播放落地动画、以线性衰减方式处理落地水平位移。
* 对外查询接口：
  * `CanStartCombat`：`Idle` / `Run` / `Sprint` / 下蹲保持阶段。
  * `CanStartDash`：`Idle` / `Run` / `Sprint`。
  * `CanStartSlide`：`Idle` / `Run` / `Sprint`。
  * `CanSlideFromCrouch`：下蹲保持阶段且本帧开始有方向输入（摇杆上升沿）。
  * `IsCrouchHold`：下蹲保持阶段。
  * `IsSprintPhase`：疾跑子阶段。

### 5.2 Airborne（空中）

内部阶段：`Rise` / `ApexFall` / `Fall`。进入时读取 `LocomotionStateMachine.ConsumePendingJumpEntry()`。

* `JumpEntry.Ground`：施加一次向上 `Jump.JumpVelocity`，播放 `Jump`；速度降到 `<= 0` 进入 `ApexFall`，播放 `JumpFall` 持续 `Air.ApexFallTime`，之后进入 `Fall` 循环 `Fall`。
* `JumpEntry.Sprint`：施加相同起跳速度（当前普通跳与冲刺跳起跳速度统一为 `Jump.JumpVelocity`），播放 `DashJump`；过顶点后直接进入 `Fall`，播放 `DashFall`。
* `JumpEntry.Fall`：从平台边缘落下，进入即处于 `Fall` 阶段，垂直速度取 `min(当前垂直速度, 0)`，播放 `Fall`。
* 水平控制：每帧读取方向输入，有输入时直接把水平速度设为 `±_airSpeed` 并更新朝向，无输入时清零；`_airSpeed` 在进入时按入口选择 `Move.RunSpeed`（普通）或 `Move.SprintSpeed`（冲刺）。当前没有空中加减速过渡参数。
* 重力与最大下落速度由 `PlayerMotor` 按 `Physics.Gravity` / `Physics.MaxFallSpeed` 推进。
* 落地：当 `VerticalVelocity <= 0` 且 `Context.Grounded` 为 `true` 时，清零垂直速度并 `EnterGround(PickLandKind())`：
  * `JumpEntry.Sprint` → `LandKind.DashLand`；
  * 其他入口且 `Fall` 阶段累计时间 `>= Air.HeavyLandFallTime` → `LandKind.HeavyLand`；
  * 其他 → `LandKind.Land`。

### 5.3 Climb（占位）

枚举保留 `Climb`，状态未注册、未实现。后续加入攀爬路径时同样由 `LocomotionStateMachine` 管理，不增加组合状态。

## 6. 行为层

状态枚举：`ActionStateId` = `None` / `Combat` / `Dash` / `Slide` / `Roll`（占位）/ `Interaction`（占位）。

`ActionNoneState` 是唯一入口解析器，仅在 `Input.Enabled` 时响应：

1. `AttackPressed` 且 `Locomotion.CanStartCombat` → 解析 `PendingAttackEntry`，切 `Combat`。
   * 下蹲保持 → `AttackEntry.Crouch`；
   * 疾跑阶段 → `AttackEntry.Sprint`；
   * 其他 → `AttackEntry.Ground`。
2. `SprintPressed` 且 `Locomotion.CanStartDash` → 切 `Dash`。
3. `CrouchPressed` 且正在移动且 `Locomotion.CanStartSlide` → 切 `Slide`。
4. 下蹲保持且摇杆从无到有 → 切 `Slide`。

### 6.1 Combat（战斗）

* 进入时读取并复位 `Context.PendingAttackEntry`，通过 `AttackTable.EntryFor(entry)` 取首招（`Crouch` → `Crouch_1`、`Sprint` → `Sprint_1`、其他 → `Light_1`）。
* 启动时消费一次输入缓冲中的 `Attack`，`AttackRunner.Begin(firstAttack)` 开始时间轴。
* 每帧：若 `Context.Grounded == false`，立即切回 `None`；否则根据当前招式定义更新攻击水平位移，并 `AttackRunner.Tick(dt)`，时间轴结束后切回 `None`。
* 行为动画：`AttackRunner` 通过 `PlayerAnimationDriver.SetAction(stateName, animSpeed, restart: true)` 提交当前招式动画；退出时 `AttackRunner.Stop()` 并 `Animation.ClearAction()`，恢复运动层基础动画。
* 水平位移：招式 `canMove == true` 时，位移速度取 `moveVelocity.x * Facing`，在 `duration` 内线性衰减到 0，通过 `Motor.SetHorizontal` 提交。

### 6.2 Dash（冲刺）

* 进入时固定朝向 `Context.Facing` 与垂直速度为 0，水平速度设为 `±Dash.Speed`，播放 `Dash` 动画。
* 每帧若 `!Grounded` 切回 `None`。
* 任意阶段按攻击 → 写入 `PendingAttackEntry.Sprint`，切 `Combat`。
* 时间达到 `Dash.CancelTime` 后：
  * 再次按冲刺 → `ActionStateMachine.Restart(Dash)`；
  * 按住冲刺且有方向输入 → 切 `None`（由运动层根据当前输入继续疾跑）；
  * 后摇阶段水平速度从 `Dash.Speed` 线性衰减到 0（`Duration - CancelTime` 区间）。
* 达到 `Dash.Duration` 后切回 `None`。

### 6.3 Slide（滑铲）

* 进入时按方向输入取滑铲方向（无输入取 `Context.Facing`），锁垂直速度为 0，水平速度设为 `±Slide.Speed`，播放 `Slide` 动画。
* 每帧若 `!Grounded` 切回 `None`。
* 时间达到 `Slide.CancelTime` 后：
  * 按攻击 → 写入 `PendingAttackEntry.Ground`，切 `Combat`；
  * 按冲刺 → 切 `Dash`；
  * 再按下蹲键 → 切 `None`；
  * 后摇阶段水平速度从 `Slide.Speed` 线性衰减到 0（`Duration - CancelTime` 区间）。
* 达到 `Slide.Duration` 后切回 `None`。

## 7. 招式与配置

### 7.1 AttackDefinition（招式资源）

`AttackDefinition` 是 ScriptableObject，资源位于 `Assets/Resources/Combat/Attacks/`，通过 `AttackTable` 按名称加载：

* `Light_1` ~ `Light_4`：地面轻攻击连段入口；
* `Crouch_1`：下蹲攻击；
* `Sprint_1`：疾跑 / 冲刺攻击。

字段：

|字段|作用|
|-|-|
|`stateName`|Animator 状态名（不是 clip 名）|
|`animSpeed`|动画播放倍率，只影响表现，不影响逻辑计时|
|`duration`|招式总逻辑时长（需手填，等于片段时长）|
|`cancelTime`|允许派生下一招的时间点|
|`inputBuffer`|提前输入的缓冲有效期|
|`hitboxes`|命中判定数据（占位，当前不读取）|
|`requireHit`|派生是否要求命中（占位，当前不读取）|
|`canMove` / `moveVelocity`|攻击期间是否带水平位移及初速|
|`transitions`|派生表：输入类型与目标招式|

`AttackRunner` 用自身累计的逻辑时间推进：到达 `cancelTime` 后尝试从 `transitions` 匹配输入并读取 `InputBuffer` 中的 `Attack`，允许时切换下一招并重置本招计时；否则在 `duration` 结束后返回完成。切换招式时重置本招记录，不重新进入 `Combat` 状态。

当前连招输入只映射 `InputCommand.Attack` → `AttackInput.Light`，`Heavy` / `Skill` 为占位。

### 7.2 PlayerConfig（玩家配置）

资源路径：`Assets/Resources/Configs/PlayerConfig.asset`，场景中 `乔安娜` 的 `PlayerController` 已引用该资产；缺失时回退 `Resources.Load("Configs/PlayerConfig")`，再缺失则用代码默认值并报错。

|分组|字段|
|-|-|
|`Move`|`RunSpeed`、`SprintSpeed`、`RunStartTime`、`RunStopTime`、`SprintStopTime`、`StopRunAnimSpeed`|
|`Jump`|`JumpVelocity`|
|`Physics`|`Gravity`、`MaxFallSpeed`|
|`Air`|`ApexFallTime`、`HeavyLandFallTime`、`LandDuration`、`HeavyLandDuration`、`DashLandDuration`|
|`Dash`|`Speed`、`Duration`、`CancelTime`|
|`Slide`|`Speed`、`Duration`、`CancelTime`|
|`Crouch`|`EnterTime`、`ExitTime`|
|`Control`|`HurtStunTime`、`InvincibilityTime`|

## 8. 核心服务

### 8.1 PlayerContext

玩家黑板，提供：

* 组件与服务：`Transform`、`Rb`、`Anim`、`Config`、`Input`、`InputBuffer`、`Motor`、`Animation`、`Arbiter`、`AttackRunner`。
* 三个状态域：`Control`、`Locomotion`、`Action`。
* 跨域共享状态：`Facing`、`Grounded`、`PendingAttackEntry`。
* `SetFacing(float direction)`：更新朝向并翻转动画挂点（`Anim.transform`）的 X 缩放。

### 8.2 PlayerInput 与 InputBuffer

* `PlayerInput` 包装 `InputReader`，暴露 `MoveAxis`、`JumpPressed` / `JumpHeld`、`AttackPressed`、`SprintPressed` / `SprintHeld`、`CrouchPressed` / `CrouchHeld`。
* `Sample()` 每帧采样一次；`Enabled == false` 时输出全部清零，不向缓冲记录任何按键。
* 采样时把离散按键写入 `InputBuffer`：`Attack`、`Jump`、`Sprint → Dash`、`Crouch → Slide`，记录 `Time.time`。
* `InputBuffer.TryConsume(command, maxAge, now)` 在有效期内消费并移除记录；`Clear()` 清空全部。

### 8.3 PlayerMotor

* 三个独立速度通道：主动水平速度 `SetHorizontal`、主动垂直速度 `SetVertical`、外力速度 `SetExternalVelocity` / `ClearExternalVelocity`。
* `GravityEnabled` 控制是否每帧叠加 `Physics.Gravity * dt` 并钳制到 `Physics.MaxFallSpeed`。
* `Tick(dt)` 合并三个通道后写入 `Rigidbody2D.linearVelocity`；地面状态禁用重力并每帧清零垂直速度，空中状态开启重力。
* 招式位移、击退与主动水平速度互不覆盖：击退写入外力通道，状态结束只清自己的通道或外力。

### 8.4 PlayerAnimationDriver

* 三层动画名与倍率：控制层 `SetControl` / `ClearControl`、行为层 `SetAction` / `ClearAction`、基础运动层 `SetBase`。
* `Tick()` 选择优先级最高的有效层：控制层（倍率 1）> 行为层 > 基础层。
* 动画名或版本号变化时调用 `Animator.Play(name, 0, 0f)`；相同动画需要重播时使用 `restart: true` 递增版本号。
* 倍率变化时才写入 `Animator.speed`。

### 8.5 PlayerRequestArbiter

* `Submit(PlayerRequestType type, Vector2 velocity = default, float duration = 0f)` 提交同帧控制请求。
* 同一帧保留优先级最高的请求（`Death=0 < Hurt=1 < Busy=2`，数值越小优先级越高），`Process()` 交给 `Control.ApplyRequest`，处理完清空待处理请求。

## 9. 场景与资源接入

* 玩家对象 `乔安娜`：
  * `Rigidbody2D`：Dynamic，`gravityScale = 0`，`freezeRotation`，`collisionDetectionMode = Discrete`；速度由 `PlayerMotor` 写入。
  * `BoxCollider2D`：用于落地检测，`usedByEffector = false`。
  * `PlayerController`：Inspector 绑定 `PlayerConfig` 资产、子节点 `Visual` 上的 `Animator` 与自身的 `Rigidbody2D`。
  * Animator 挂在子节点 `Visual`，Controller 为 `Assets/Art/ThirdParty_PixelPacks/乔安娜/Player.controller`。
* 空中平台使用 `PlatformEffector2D`（`useOneWay = true`）+ `BoxCollider2D.usedByEffector = true` 实现只能从上方落住的单向平台；主地面保持实心碰撞。
* 动画状态名集中定义在 `PlayerAnim`，与 `Player.controller` 的 state 名称一致；名称错误时 `Animator.Play` 只会输出错误日志，不抛异常。

## 10. 扩展约定

* **新增运动路径**（如 `Climb`）：在 `LocomotionStateId` 保留枚举，在 `LocomotionStateMachine` 注册状态类；子阶段仍在状态内部维护，不拆成多个 FSM 状态。进入空中 / 地面通过 `EnterAir(JumpEntry)`、`EnterGround(LandKind)` 携带入口数据。
* **新增行为**（如 `Roll`、`Interaction`）：实现 `ActionStateBase` 并在 `ActionStateMachine` 注册；由 `ActionNoneState` 根据运动层查询接口触发；行为动画统一走 `SetAction`，退出时 `ClearAction`。
* **新增招式**：创建 `AttackDefinition` 资源放入 `Resources/Combat/Attacks/`，在 `AttackTable` 添加入口并按需在 `AttackEntry` 增加枚举值；从动作触发时写入 `PendingAttackEntry`。连招派生通过 `transitions` 配置完成，不需要新增状态类。
* **新增控制状态**（如击退独立状态）：实现 `ControlStateBase` 并注册，对外接口经 `PlayerRequestArbiter` 提交；需要中断行为时调用 `Action.ForceStop()`。
* **强制中断**：外部只提交请求，由 `ControlStateMachine.ApplyRequest` 决定是否接受；无敌等条件检查集中在控制层，不在业务调用方重复判断。

## 11. 当前范围

* 已实现：控制层四状态、地面 / 空中运动、下蹲三段、起跑 / 停步过渡、落地三类型、普通与冲刺跳跃、攻击 / 冲刺 / 滑铲行为、攻击连段与输入缓冲、受击 / 受控 / 死亡的输入屏蔽与击退外力。
* 占位未实现：`Climb`、`Roll`、`Interaction` 状态；`AttackEntry.Air` 与空中攻击；`AttackInput.Heavy` / `Skill`。
* 说明：控制层目前没有受击 / 受控 / 死亡动画片段，不覆盖动画；`PlayerAnimationDriver.SetControl` 已预留接口。
* 空中水平移动为直接设置速度，无独立加减速参数；`Dash` 与 `Slide` 的取消窗口与后摇衰减均由各自状态处理，不进入运动层。
