using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMoveState : SkeletonGroundedState
{
    public SkeletonMoveState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName, _enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        enemy.SetVelocity(enemy.moveSpeed * enemy.currentFacingDir, rb.velocity.y);
        bool blocked = enemy.IsWallDetected() || !enemy.IsGroundDetected();
        if (blocked)
        {
            enemy.Flip();    //使用flip
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
