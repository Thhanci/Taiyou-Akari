using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] protected LayerMask whatIsPlayer;

    [Header("Stunned info")]
    // 眩晕时间
    public float stunDuration;
    // 眩晕时速度
    public Vector2 stunDirection;
    // 执行动画animation，执行到对应关键帧，执行事件，设置canBeStunned=true/false
    protected bool canBeStunned;
    [SerializeField] protected GameObject counterImage;

    [Header("Move info")]
    public float moveSpeed;
    public float idleTime;
    public float battleTime;
    private float defaultMoveSpeed;

    [Header("Attack info")]
    public float attackDistance;
    public float attackCooldown;
    [HideInInspector] public float lastTimeAttacked;

    public EnemyStateMachine stateMachine { get; private set; }
    public string lastAnimBoolName { get; private set; }//用来存储“上一个播放的动画名称”//(S比如死亡动画复用上一个动画参数）

    protected virtual bool UsesBuiltinEnemyStateMachine => true;//为 false 时,不创建EnemyStateMachine,由子类自管状态机
    /*          UsesBuiltinEnemyStateMachine
     决定这个敌人要不要用父类 Enemy 里自带的 EnemyStateMachine（骷髅的状态机）。

    true（默认）：像skeleton一样，Enemy 会创建并每帧更新 stateMachine。
    false（蛋糕虫重写）：不创建、不更新这套内置状态机，改由子类自己的状态机去跑。

     */

    // 玩家是否还能被敌人当作攻击目标：血量必须 >0（死亡或等待复活期间为 false，骷髅等不再追击/出刀）
    public static bool IsPlayerAliveForEnemyAttacks()
    {
        if (PlayerManager.instance == null || PlayerManager.instance.player == null)
            return false;
        CharacterStats ps = PlayerManager.instance.player.stats;
        return ps != null && ps.currentHealth > 0;
    }

    protected override void Awake()
    {
        base.Awake();
        if (UsesBuiltinEnemyStateMachine)
            stateMachine = CreateEnemyStateMachine();
        defaultMoveSpeed = moveSpeed;
    }

    //仅在UsesBuiltinEnemyStateMachine   为true  时 调用
    protected virtual EnemyStateMachine CreateEnemyStateMachine() => new EnemyStateMachine();

    protected override void Update()
    {
        base.Update();
        if (UsesBuiltinEnemyStateMachine && stateMachine != null)
            stateMachine.currentState.Update();
    }

    public virtual void AssignLastAnimName(string _animBoolName) => lastAnimBoolName = _animBoolName;

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        float factor = 1f - _slowPercentage;
        moveSpeed *= factor;
        anim.speed *= factor;
        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();
        moveSpeed = defaultMoveSpeed;
    }

    public virtual void FreezeTime(bool _timeFrozen)
    {
        moveSpeed = _timeFrozen ? 0 : defaultMoveSpeed;
        anim.speed = _timeFrozen ? 0 : 1;
    }

    protected virtual IEnumerator FreezeTimerFor(float _seconds)
    {
        FreezeTime(true);
        yield return new WaitForSeconds(_seconds);
        FreezeTime(false);
    }

    #region Counter Attack Window
    // 执行动画animation，执行到对应关键帧，执行事件，设置canBeStunned=true/false
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        counterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        counterImage.SetActive(false);
    }
    #endregion

    // 可以弹反
    public virtual bool CanBeStunned()
    {
        if (canBeStunned)
        {
            // 结束红框提升
            CloseCounterAttackWindow();
            return true;
        }
        return false;
    }

    public virtual void AnimationFinishTrigger()
    {
        if (UsesBuiltinEnemyStateMachine && stateMachine != null)
            stateMachine.currentState.AnimationFinishTrigger();
    }

    public virtual RaycastHit2D IsPlayerDetected()
    {
        Vector2 castDir = Vector2.right * currentFacingDir;
        return Physics2D.Raycast(wallDetector.position, castDir, 50, whatIsPlayer);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * currentFacingDir, transform.position.y));
    }
}
