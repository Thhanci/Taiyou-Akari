using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 定义class类Player
public class Player : Entity
{
    [Header("Attack details")]
    // public float[] attackMovement; // 数组
    public Vector2[] attackMovement;
    public float counterAttackDuration = .2f;
    // 物伤打中后，额外触发魔法伤害的概率（0.1 = 10%）。攻击时写成 AddMagicAttack(敌人, addMagicAttackChance) 把概率传进去。
    [Range(0f, 1f)] public float addMagicAttackChance = 0.1f;//在 Inspector 中把变量显示为滑动条，值的范围限制在 0 到 1 之间。
    public bool isBusy { get; private set; }

    [Header("Move info")]
    public float moveSpeed = 12f;
    public float jumpForce;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpForce;

    [Header("Dash info")]
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashDir { get; private set; }

    public SkillMananger skill { get; private set; }

    private Vector3 initialSpawnPosition;

    // 如果想允许子类修改，用 protected set: public GameObject sword { get; protected set; }
    public GameObject sword { get; private set; }

    #region States
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallSlideState wallSlide { get; private set; }
    public PlayerWallJumpState wallJump { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerPrimaryAttackState primaryAttack { get; private set; }
    public PlayerCounterAttackState counterAttack { get; private set; }
    public PlayerAimSwordState aimSword { get; private set; }
    public PlayerCatchSwordState catchSword { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlide = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJump = new PlayerWallJumpState(this, stateMachine, "Jump");
        // 对应animator里的bool变量Attack
        primaryAttack = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        counterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");
        // 类，状态机，animator动画参数名
        aimSword = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSword = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        deadState = new PlayerDeadState(this, stateMachine, "Die");
        initialSpawnPosition = transform.position;
    }

    protected override void Start()
    {
        base.Start();
        skill = SkillMananger.instance;
        // 初始状态是idleState
        stateMachine.Initialize(idleState);
        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();
        // 死亡等待复活期间：不响应冲刺/水晶，避免从 Die 状态被切走
        if (stateMachine.currentState == deadState)
            return;

        CheckForDashInput();

        // skill=SkillMananger.instance;
        if (Input.GetKeyDown(KeyCode.F))
            skill.crystal.CanUseSkill();
    }

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        float factor = 1f - _slowPercentage;
        moveSpeed *= factor;
        jumpForce *= factor;
        dashSpeed *= factor;
        anim.speed *= factor;
        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();
        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public void AssignNewSword(GameObject _newSword)
    {
        sword = _newSword;
    }

    public void CatchTheSword()
    {
        // sword = null; // 关键：回收时立刻置空，不然有可能极少的概率出现第二把无法回收的剑。
        stateMachine.ChangeState(catchSword);
        // Destroy(sword, 2f); // 2秒后销毁 sword
        Destroy(sword);
    }

    // IEnumerator（枚举器）coroutine协程
    public IEnumerator BusyFor(float _seconds)
    {
        // 1. 先设置忙碌
        isBusy = true;
        // yield return = 按暂停 WaitForSeconds(2) = 暂停2秒 2秒后自动继续播放后面的内容
        yield return new WaitForSeconds(_seconds);
        // 3. 2秒后才执行这句
        isBusy = false;
    }

    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();

    // 按 chance 概率，给 target 再打一段魔法伤害（和水晶一样走 DoMagicalDamage）
    public void AddMagicAttack(CharacterStats target, float chance)
    {
        if (target == null)
            return;
        if (Random.Range(0f, 1f) < chance)
            stats.DoMagicalDamage(target);
    }

    private void CheckForDashInput()
    {
        // 贴墙的时候不许冲刺
        if (IsWallDetected())
            return;

        // 必须用 && 短路：CanUseSkill() 在就绪时会调用 UseSkill() 并重置冷却，不能每帧都执行。
        if (!Input.GetKeyDown(KeyCode.LeftShift) || !SkillMananger.instance.dash.CanUseSkill())
            return;

        dashDir = Input.GetAxisRaw("Horizontal");
        if (dashDir == 0)
            dashDir = currentFacingDir;
        stateMachine.ChangeState(dashState);
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState); // 播放 Die 相关 Animator 状态，具体由 PlayerDeadState 驱动
    }

    public void ResetAtHome()   //肉鸽要素2：死亡重置  //RespawnAtInitialSpawn      Respawn  vi.重生   initial  adj.开始的,最初的    Spawn   v.产卵；引发，促生；大量生产
    {                           //家home family    //Place of Birth 出生点
        // 回到 Awake 记录的出生坐标，清空速度，从待机重新开始操作
        transform.position = initialSpawnPosition;
        SetZeroVelocity();
        stateMachine.ChangeState(idleState);
    }
}
