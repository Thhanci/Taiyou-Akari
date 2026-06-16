using UnityEngine;

// groundstate keycode.Q
public class PlayerCounterAttackState : PlayerState
{
    private bool canCreateClone;

    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        canCreateClone = true;
        currentStateTimer = player.counterAttackDuration;
        player.anim.SetBool("SuccessfulCounterAttack", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.SetZeroVelocity();

        // 是OverlapCircleAll而不是OverCircle
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackHitbox.position, player.attackHitboxRadius);
        foreach (var hit in colliders)
        {
            Enemy foe = hit.gameObject.GetComponent<Enemy>();
            if (foe != null && foe.CanBeStunned())
            {
                // any value bigger than 1
                // 给你足够的时间完成弹反，并设置SuccessfulCounterAttack为true，退出该状态
                // 计时器大是为了以免反击成功，却因为计时结束退出了反击攻击动画
                currentStateTimer = 10;
                player.anim.SetBool("SuccessfulCounterAttack", true);
                if (canCreateClone)
                {
                    canCreateClone = false;
                    player.skill.clone.CreateCloneOnCounterAttack(hit.transform);
                }
            }
        }

        if (currentStateTimer < 0 || triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}
