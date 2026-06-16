using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 收剑状态
public class PlayerCatchSwordState : PlayerState
{
    private Transform sword;

    public PlayerCatchSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        sword = player.sword.transform;
        if (player.transform.position.x > sword.position.x && player.currentFacingDir == 1)
            player.Flip();
        else if (player.transform.position.x < sword.position.x && player.currentFacingDir == -1)
            player.Flip();
        rb.velocity = new Vector2(player.swordReturnImpact * -player.currentFacingDir, rb.velocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        // 剑来的时候挺.01秒禁止移动 // 默认.1f
        player.StartCoroutine(player.BusyFor(.01f));
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}
