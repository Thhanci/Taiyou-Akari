using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 寻敌 // attackDistance太短，会导致player在skeleton脸上不动时，skeleton砍几下就不砍了
// （player摩擦力太小，被skeleton推着在地上平移）（增加attackDistance）
public class SkeletonBattleState : EnemyState
{
    private Transform player;
    // _enemyBase临时参数
    private Enemy_Skeleton enemy;
    private int moveDir;

    public SkeletonBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        // 玩家血量已空：退出追击，回待机（避免死亡动画播放期间仍走位/出手）
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
        {
            stateMachine.ChangeState(enemy.idleState);
            return;
        }

        // 朝玩家移动；距离小于 attackDistance 且冷却结束则切到 Attack 状态
        RaycastHit2D playerHit = enemy.IsPlayerDetected();
        if (playerHit)
        {
            currentStateTimer = enemy.battleTime;
            if (playerHit.distance < enemy.attackDistance)
            {
                if (CanAttack())
                    stateMachine.ChangeState(enemy.attackState);
                // Tip：添加return以解决骷髅抽搐问题
                return;
            }
        }
        else
        {
            if (currentStateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) > 10)
                stateMachine.ChangeState(enemy.idleState);
        }

        if (player.position.x > enemy.transform.position.x)
            moveDir = 1;
        else if (player.position.x < enemy.transform.position.x)
            moveDir = -1;

        enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);

        bool blocked = enemy.IsWallDetected() || !enemy.IsGroundDetected();
        if (blocked)
        {
            enemy.Flip();
            stateMachine.ChangeState(enemy.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            enemy.lastTimeAttacked = Time.time;//Time.time 是 从进入 Play 模式（或场景加载）开始算起的秒数，类型是 float。
            return true;
        }
        return false;
    }
}
