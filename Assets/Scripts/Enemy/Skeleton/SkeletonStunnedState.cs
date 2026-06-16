using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonStunnedState : EnemyState
{
    private Enemy_Skeleton enemy;

    public SkeletonStunnedState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        // (方法名字, 开始时间, 间隔时间)
        enemy.fx.InvokeRepeating("RedColorBlink", 0, .1f);
        currentStateTimer = enemy.stunDuration;
        // enemy.SetVelocity(-enemy.currentFacingDir*enemy.stunDirection.x,enemy.stunDirection.y);
        // setVelocity的x速度和flip捆绑了，直接用vector2就不会反转
        rb.velocity = new Vector2(-enemy.currentFacingDir * enemy.stunDirection.x, enemy.stunDirection.y);
    }

    public override void Exit()
    {
        base.Exit();
        // Invoke("方法", 2f) 2秒后执行一次
        enemy.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();
        if (currentStateTimer < 0)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
