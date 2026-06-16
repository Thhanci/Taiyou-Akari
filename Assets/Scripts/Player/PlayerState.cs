using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected Rigidbody2D rb;
    protected float xInput;
    protected float yInput;
    protected string animBoolName;
    // 默认是0，不断减帧时间deltatime
    protected float currentStateTimer;
    // 动画完成标志
    protected bool triggerCalled;

    // 构造体
    public PlayerState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName)
    {
        player = _player;
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        player.anim.SetBool(animBoolName, true);
        rb = player.rb;
        // 默认未完成
        triggerCalled = false;
    }

    public virtual void Update()
    {
        currentStateTimer -= Time.deltaTime;
        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");
        float verticalSpeed = rb.velocity.y;
        player.anim.SetFloat("yVelocity", verticalSpeed);
    }

    public virtual void Exit()
    {
        player.anim.SetBool(animBoolName, false);
    }

    // 调用函数标志：标记为完成动画
    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}
