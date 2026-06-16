using UnityEngine;

public class CakeInsectBattleState : CakeInsectState
{
    private Transform player;
    private int moveDir;

    public CakeInsectBattleState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName) : base(owner, machine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
        {
            stateMachine.ChangeState(enemy.idleState);
            return;
        }

        RaycastHit2D playerHit = enemy.IsPlayerDetected();
        if (playerHit)
        {
            currentStateTimer = enemy.battleTime;
            if (playerHit.distance < enemy.attackDistance)
            {
                if (CanAttack())
                    stateMachine.ChangeState(enemy.attackState);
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

        enemy.SetVelocity(enemy.GetEffectiveMoveSpeed() * moveDir, rb.velocity.y);

        bool blocked = enemy.IsWallDetected() || !enemy.IsGroundDetected();
        if (blocked)
        {
            enemy.Flip();
            stateMachine.ChangeState(enemy.idleState);
        }
    }

    private bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            enemy.lastTimeAttacked = Time.time;
            return true;
        }
        return false;
    }
}
