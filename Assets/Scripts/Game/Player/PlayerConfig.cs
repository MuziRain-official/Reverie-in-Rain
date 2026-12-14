using System;
using UnityEngine;

namespace Reverie.Game
{
    /// <summary>
    /// 玩家基础配置：移动、跳跃、物理、空中、冲刺、滑铲、下蹲与控制层的全部手感参数。
    /// 资源位于 Assets/Resources/Configs/PlayerConfig.asset，Inspector 中按分组展开调试。
    /// 招式数据由 AttackDefinition 资源独立配置，不在本配置中重复。
    /// </summary>
    [CreateAssetMenu(menuName = "Reverie/Player/Player Config", fileName = "PlayerConfig_")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("地面移动")]
        public MovementSettings Move = new MovementSettings();

        [Header("跳跃")]
        public JumpSettings Jump = new JumpSettings();

        [Header("物理")]
        public PhysicsSettings Physics = new PhysicsSettings();

        [Header("空中与落地")]
        public AirSettings Air = new AirSettings();

        [Header("冲刺")]
        public DashSettings Dash = new DashSettings();

        [Header("滑铲")]
        public SlideSettings Slide = new SlideSettings();

        [Header("下蹲")]
        public CrouchSettings Crouch = new CrouchSettings();

        [Header("控制层")]
        public ControlSettings Control = new ControlSettings();

        /// <summary>地面水平移动参数：奔跑、疾跑、起跑加速与停步减速。</summary>
        [Serializable]
        public class MovementSettings
        {
            public float RunSpeed = 6f;           // 奔跑最大速度
            public float SprintSpeed = 9f;        // 疾跑最大速度
            public float RunStartTime = 0.25f;    // 起跑加速时长（与起跑片段一致）
            public float RunStopTime = 0.25f;     // 奔跑停步时长
            public float SprintStopTime = 0.583f; // 疾跑停步时长
            public float StopRunAnimSpeed = 1.5f; // 停步动画播放倍率
        }

        /// <summary>跳跃初速度。</summary>
        [Serializable]
        public class JumpSettings
        {
            public float JumpVelocity = 10f;      // 起跳初速度
        }

        /// <summary>重力与下落速度限制。</summary>
        [Serializable]
        public class PhysicsSettings
        {
            public float Gravity = -24f;          // 重力加速度
            public float MaxFallSpeed = -18f;     // 最大下落速度
        }

        /// <summary>空中阶段与落地判定参数。</summary>
        [Serializable]
        public class AirSettings
        {
            public float ApexFallTime = 0.25f;     // 跳跃顶点过渡片段时长
            public float HeavyLandFallTime = 0.52f; // 下落时长达到该值判定为重落地
            public float LandDuration = 0.25f;      // 普通落地锁定时长
            public float HeavyLandDuration = 0.833f; // 重落地锁定时长
            public float DashLandDuration = 1.083f;  // 冲刺落地锁定时长
        }

        /// <summary>冲刺位移参数：总时长与后摇取消窗口开启时刻。</summary>
        [Serializable]
        public class DashSettings
        {
            public float Speed = 12f;             // 冲刺速度
            public float Duration = 0.5f;         // 冲刺总时长
            public float CancelTime = 0.25f;      // 后摇取消窗口开启时刻
        }

        /// <summary>滑铲位移参数：总时长与后摇取消窗口开启时刻。</summary>
        [Serializable]
        public class SlideSettings
        {
            public float Speed = 8f;              // 滑铲速度
            public float Duration = 0.833f;       // 滑铲总时长
            public float CancelTime = 0.5f;       // 后摇取消窗口开启时刻
        }

        /// <summary>下蹲三段式动画时长。</summary>
        [Serializable]
        public class CrouchSettings
        {
            public float EnterTime = 0.333f;      // 下蹲进入时长
            public float ExitTime = 0.417f;       // 起身退出时长
        }

        /// <summary>控制层参数：受击硬直、眩晕时长与无敌时间。</summary>
        [Serializable]
        public class ControlSettings
        {
            public float HurtStunTime = 0.25f;    // 受击硬直时长
            public float StunTime = 0.5f;         // 眩晕时长
            public float InvincibilityTime = 0.5f; // 受击后的无敌时长
        }
    }
}
