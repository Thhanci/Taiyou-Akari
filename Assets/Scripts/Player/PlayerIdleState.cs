using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetZeroVelocity();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (xInput == player.currentFacingDir && player.IsWallDetected())
            return;
        bool hasHorizontalInput = xInput != 0;
        bool notBusy = !player.isBusy;
        if (hasHorizontalInput && notBusy)
            stateMachine.ChangeState(player.moveState);
    }
}
