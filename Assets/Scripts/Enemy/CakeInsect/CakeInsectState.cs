using UnityEngine;


//蛋糕虫状态基类；与 EnemyState  平行

public abstract class CakeInsectState
{
    protected readonly Enemy_CakeInsect enemy;
    protected readonly CakeInsectStateMachine stateMachine;
    private readonly string animBoolName;

    protected Rigidbody2D rb;
    protected float currentStateTimer;
    protected bool triggerCalled;

    protected CakeInsectState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName)
    {
        enemy = owner;
        stateMachine = machine;
        this.animBoolName = animBoolName;
    }

    public virtual void Update()
    {
        currentStateTimer -= Time.deltaTime;
    }

    public virtual void Enter()
    {
        triggerCalled = false;
        rb = enemy.rb;
        enemy.anim.SetBool(animBoolName, true);
    }

    public virtual void Exit()
    {
        enemy.anim.SetBool(animBoolName, false);
        enemy.AssignLastAnimName(animBoolName);
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}
