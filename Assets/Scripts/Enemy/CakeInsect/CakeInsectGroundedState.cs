using UnityEngine;

public class CakeInsectGroundedState : CakeInsectState
{
    protected Transform player;

    protected CakeInsectGroundedState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName)
        : base(owner, machine, animBoolName)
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
        bool playerInSight = enemy.IsPlayerDetected();
        bool veryClose = Vector2.Distance(enemy.transform.position, player.position) < 2;
        if (!Enemy.IsPlayerAliveForEnemyAttacks())
            return;
        if (playerInSight || veryClose)
            stateMachine.ChangeState(enemy.battleState);
    }
}
