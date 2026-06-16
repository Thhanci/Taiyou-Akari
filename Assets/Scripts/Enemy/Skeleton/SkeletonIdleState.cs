using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonIdleState : SkeletonGroundedState
{

    //EnemyState.cs   :   enemyBase.anim.SetBool(animBoolName, true);
    //Enemy_Skeleton.cs  :   idleState = new SkeletonIdleState(this, stateMachine, "Idle", this);
    //Enemy_Skeleton 继承自 Enemy，所以这个实例 同时也是 Enemy，可以传给形参类型为 Enemy 的构造函数。这在 C# 里叫 里氏替换：子类实例可以当作父类用。
    public SkeletonIdleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName, _enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
        currentStateTimer = enemy.idleTime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (currentStateTimer < 0)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}

