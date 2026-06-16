using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_SkeletonAnimationTriggers : MonoBehaviour
{
    private Enemy_Skeleton enemy => gameObject.GetComponentInParent<Enemy_Skeleton>();

    private void AnimationTrigger()
    {
        enemy.AnimationFinishTrigger();
    }

    // 动画事件：挥刀命中框检测；玩家已死则不再结算伤害（与状态机里停攻一致）
    private void AttackTrigger()
    {
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
            return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackHitbox.position, enemy.attackHitboxRadius);
        foreach (var hit in colliders)
        {
            if (hit.gameObject.GetComponent<Player>() == null)
                continue;
            PlayerStats target = hit.gameObject.GetComponent<PlayerStats>();
            // 物伤：力量+damage，可走暴击、护甲、闪避；法伤：三元素+智力，走魔抗与元素异常（与物伤同一次挥击结算）
            enemy.stats.DoDamage(target);
            enemy.stats.DoMagicalDamage(target);
        }
    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();//弹反，敌人头上红框
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}



/*
 
玩家弹反:

1. 触发：站在地上按 Q
PlayerGroundedState.cs 里，每帧检测按键，按下 Q 就切到弹反状态：

        if (Input.GetKeyDown(KeyCode.Q))
            stateMachine.ChangeState(player.counterAttack);

2. 弹反状态：PlayerCounterAttackState.cs
进入状态时（Enter）：

计时器设为 counterAttackDuration（默认约 0.2 秒，在 Player.cs 里可调）。
动画参数 SuccessfulCounterAttack 先设为 false。
每帧 Update 里：

速度清零（原地弹反）。

用 player.attackHitbox 为圆心、player.attackHitboxRadius 为半径 做 OverlapCircleAll，扫范围内的碰撞体。

对每个碰撞体取 Enemy；若 foe.CanBeStunned() 为 true（敌人正处在弹反窗口、canBeStunned 为真），则视为弹反成功：

把计时器拉到 10，避免马上退出状态、动画播不完。
SuccessfulCounterAttack = true（Animator 里成功弹反分支）。
若技能允许，在敌人位置召唤分身：CreateCloneOnCounterAttack(hit.transform)。
当 currentStateTimer < 0 或 动画事件触发 triggerCalled 时，回到 idleState。











文件	作用
Assets/Scripts/Player/PlayerGroundedState.cs
按 Q 进入弹反
Assets/Scripts/Player/PlayerCounterAttackState.cs
弹反持续检测与成功逻辑
Assets/Scripts/Player/Player.cs
counterAttackDuration、注册 counterAttack 状态
Assets/Scripts/Enemy/Enemy.cs
CanBeStunned / 弹反窗口
Assets/Scripts/Enemy/Skeleton/Enemy_SkeletonAnimationTriggers.cs
动画事件开/关窗口

 */