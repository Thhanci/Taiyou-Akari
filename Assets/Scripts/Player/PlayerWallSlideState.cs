using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.wallJump);
            return;
        }

        // X方向
        if (xInput != 0 && player.currentFacingDir != xInput)
            stateMachine.ChangeState(player.idleState);

        // Y方向
        float wallSlideY = rb.velocity.y;
        if (yInput >= 0)
            wallSlideY *= .7f;
        rb.velocity = new Vector2(0, wallSlideY);

        if (player.IsGroundDetected())
            stateMachine.ChangeState(player.idleState);
    }
}
