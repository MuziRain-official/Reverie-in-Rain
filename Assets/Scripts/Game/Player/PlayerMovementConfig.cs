using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家移动手感参数。和攻击表同理：SO = 纯参数类，Inspector 直接调。
    /// 资源位置 Assets/Resources/Configs/PlayerMovement.asset。
    ///
    /// 冲刺/滑铲的 Duration = 片段总时长（没有独立停止片段，后摇在一次性片段尾部）；
    /// CancelTime = 后摇窗口开启时刻，此后开放取消输入。
    /// </summary>
    [CreateAssetMenu(menuName = "Reverie/Player/Movement Config", fileName = "PlayerMovement_")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("地面移动（奔跑 / 疾跑）")]
        public float RunSpeed    = 6f; // 奔跑
        public float SprintSpeed = 9f; // 疾跑（按住 Shift）

        [Header("起跑 / 停步（时长 = 动画片段时长）")]
        public float RunStartTime     = 0.25f;  // 乔安娜_起跑：0 → 奔跑速度
        public float RunStopTime      = 0.25f;  // 乔安娜_奔跑停步：奔跑速度 → 0
        public float SprintStopTime   = 0.583f; // 乔安娜_疾跑停步：疾跑速度 → 0
        public float StopRunAnimSpeed = 1.5f;   // 停步播放倍率；等待时长按同倍率缩短

        [Header("跳跃（空中水平速度 = 地面速度：普通跳用奔跑速度、冲刺跳用疾跑速度，不另设空中速度）")]
        public float JumpVelocity      = 11f;  // 起跳初速（普通跳/冲刺跳一致，只是冲刺跳水平速度更大）：跳高 = v²/(2g) = 2.52m
        public float Gravity           = -24f; // 重力加速度
        public float MaxFallSpeed      = -18f; // 下落速度上限
        public float HeavyLandFallTime = 0.52f;// 下落时长超过 → 重落地（普通跳下落 0.46s < 0.52，不触发）

        [Header("冲刺（乔安娜_冲刺片段 0.5s，含尾部后摇）")]
        public float DashSpeed      = 12f;
        public float DashDuration   = 0.5f; // 总时长
        public float DashCancelTime = 0.25f;  // 后摇窗口开启时刻（冲刺段结束）

        [Header("滑铲（乔安娜_滑铲片段 0.833s，含尾部起身）")]
        public float SlideSpeed      = 8f;
        public float SlideDuration   = 0.833f; // 总时长
        public float SlideCancelTime = 0.5f;   // 后摇窗口开启时刻（滑行段结束）
    }
}
