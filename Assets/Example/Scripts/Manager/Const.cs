// // *********************************************************************************
// // # Project: JFramework
// // # Unity: 6000.3.5f1
// // # Author: 云谷千羽
// // # Version: 1.0.0
// // # History: 2025-04-20 19:04:31
// // # Recently: 2025-04-20 19:04:31
// // # Copyright: 2024, 云谷千羽
// // # Description: This is an automatically generated comment.
// // *********************************************************************************

using System;
using Astraia;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Runtime
{
    public static class TagConst
    {
        public const string Untagged = nameof(Untagged);
        public const string Respawn = nameof(Respawn);
        public const string Finish = nameof(Finish);
        public const string EditorOnly = nameof(EditorOnly);
        public const string MainCamera = nameof(MainCamera);
        public const string Player = nameof(Player);
        public const string GameController = nameof(GameController);
        public const string Ground = nameof(Ground);
        public const string Platform = nameof(Platform);
        public const string Collision = nameof(Collision);
        public const string DashQuad = nameof(DashQuad);
    }

    [NoAutoStaticsCleanup]
    public static class LayerConst
    {
        public static ContactFilter2D GroundAndCollision;
        public static ContactFilter2D Collision;

        static LayerConst()
        {
            GroundAndCollision = new ContactFilter2D();
            GroundAndCollision.SetLayerMask(LayerMask.GetMask("Ground") | LayerMask.GetMask("Collision"));
            GroundAndCollision.useTriggers = false;

            Collision = new ContactFilter2D();
            Collision.SetLayerMask(LayerMask.GetMask("Collision"));
            Collision.useTriggers = false;
        }
    }

    public static class Animations
    {
        public static readonly int Idle = Animator.StringToHash(nameof(Idle));
        public static readonly int Wait = Animator.StringToHash(nameof(Wait));
        public static readonly int Walk = Animator.StringToHash(nameof(Walk));
        public static readonly int Jump = Animator.StringToHash(nameof(Jump));
        public static readonly int Hold = Animator.StringToHash(nameof(Hold));
        public static readonly int Dash = Animator.StringToHash(nameof(Dash));
        public static readonly int Fall = Animator.StringToHash(nameof(Fall));
        public static readonly int Grab = Animator.StringToHash(nameof(Grab));
        public static readonly int Rush = Animator.StringToHash(nameof(Rush));
        public static readonly int Shuttle = Animator.StringToHash(nameof(Shuttle));
    }

    public static class Extensions
    {
        public static Tween DOFade(this SpriteRenderer component, float endValue, float duration)
        {
            var color = component.color;
            return component.Play(duration).OnUpdate(progress =>
            {
                var alpha = Mathf.Lerp(color.a, endValue, progress);
                component.color = new Color(color.r, color.g, color.b, alpha);
            });
        }
    }

    [Flags]
    public enum State
    {
        默认,
        地面 = 1 << 0,
        左墙 = 1 << 1,
        右墙 = 1 << 2,
        头顶 = 1 << 3,
        平台 = 1 << 4,

        跳跃 = 1 << 6,
        缓冲 = 1 << 7,
        攀爬 = 1 << 8,
        冲刺 = 1 << 9,
        横冲 = 1 << 11,
        竖冲 = 1 << 12,
        悬挂 = 1 << 13,
        穿梭 = 1 << 14,

        墙面 = 左墙 | 右墙,
        平面 = 平台 | 地面,
        墙顶 = 左墙 | 右墙 | 头顶,
        墙地 = 地面 | 左墙 | 右墙 | 平台,
        碰撞 = 地面 | 左墙 | 右墙 | 头顶 | 平台,
    }
}