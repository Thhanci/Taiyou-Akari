using UnityEngine;

public class CakeInsectIdleState : CakeInsectGroundedState
{
    public CakeInsectIdleState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName) : base(owner, machine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        currentStateTimer = enemy.idleTime;
    }

    public override void Update()
    {
        base.Update();
        if (currentStateTimer < 0)
            stateMachine.ChangeState(enemy.moveState);
    }
}
