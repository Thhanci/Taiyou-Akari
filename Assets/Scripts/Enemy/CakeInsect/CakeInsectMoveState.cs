using UnityEngine;

public class CakeInsectMoveState : CakeInsectGroundedState
{
    public CakeInsectMoveState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName) : base(owner, machine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        enemy.SetVelocity(enemy.GetEffectiveMoveSpeed() * enemy.currentFacingDir, rb.velocity.y);
        bool blocked = enemy.IsWallDetected() || !enemy.IsGroundDetected();
        if (blocked)
        {
            enemy.Flip();
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
