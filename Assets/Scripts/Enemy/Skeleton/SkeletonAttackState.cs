using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 攻击
public class SkeletonAttackState : EnemyState
{
    private Enemy_Skeleton enemy;

    public SkeletonAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        enemy.lastTimeAttacked = Time.time;
    }

    public override void Update()
    {
        base.Update();
        // 攻击动作中途玩家已死：打断攻击链，回到待机
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
        {
            stateMachine.ChangeState(enemy.idleState);
            return;
        }

        // 攻击态下水平速度清零，等动画事件 triggerCalled 再回 battle
        enemy.SetZeroVelocity();
        if (triggerCalled)
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}
