using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Vector2 launchVel = rb.velocity;
        launchVel.y = player.jumpForce;
        rb.velocity = launchVel;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (rb.velocity.y < 0)
            stateMachine.ChangeState(player.airState);
    }
}


/*
 
Motion（动画）	Threshold（阈值）	含义
playerFall（下落）	-1	当 yVelocity ≈ -1 时，播放下落动画
playerJump（跳跃）	1	当 yVelocity ≈ 1 时，播放跳跃动画

Threshold	触发阈值（速度达到多少时播放对应的动画）

角色上升时（yVelocity > 0）：
    速度 0 → 0.5 → 1 → 逐渐切换到 playerJump 动画

角色下降时（yVelocity < 0）：
    速度 0 → -0.5 → -1 → 逐渐切换到 playerFall 动画

 */