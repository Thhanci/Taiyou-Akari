using UnityEngine;

public class CakeInsectDeadState : CakeInsectState
{
    public CakeInsectDeadState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName) : base(owner, machine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        enemy.anim.SetBool(enemy.lastAnimBoolName, true);
        enemy.anim.speed = 0;
        enemy.cd.enabled = false;
        currentStateTimer = .15f;
    }

    public override void Update()
    {
        base.Update();
        if (currentStateTimer > 0)
            rb.velocity = new Vector2(0f, 10f);
    }
}
