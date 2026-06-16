using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGroundedState : EnemyState
{
    protected Enemy_Skeleton enemy;
    protected Transform player;

    public SkeletonGroundedState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        // 地面巡逻：射线看到玩家或距离极近时，转入战斗追击（玩家已死则不进战）
        bool playerInSight = enemy.IsPlayerDetected();
        bool veryClose = Vector2.Distance(enemy.transform.position, player.position) < 2;
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
            return;
        if (playerInSight || veryClose)
            stateMachine.ChangeState(enemy.battleState);
    }
}
