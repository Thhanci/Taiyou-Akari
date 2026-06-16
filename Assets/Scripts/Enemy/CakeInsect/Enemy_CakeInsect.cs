using UnityEngine;

public class Enemy_CakeInsect : Enemy
{
    public static int CakeInsectsKilled { get; private set; }

    [Header("Attack grow / fade (CakeInsectAttackState)")]
    [SerializeField] private int growSpeed = 2;
    [SerializeField] private int fadeSpeed = 2;

    public int GrowSpeed => growSpeed;
    public int FadeSpeed => fadeSpeed;

    [Header("SearchPlayer")]//靠近玩家加速
    //[Tooltip("与玩家距离小于等于该值（世界单位）时，移动速度乘以倍率。")]
    [SerializeField] private float playerNearbyRadius = 5f;
    [SerializeField] private float nearbyMoveSpeedMultiplier = 3f;

    //巡逻 / 追击时使用的实际水平速度（含靠近玩家倍率）
    public float GetEffectiveMoveSpeed()
    {
        if (PlayerManager.instance == null || PlayerManager.instance.player == null)
            return moveSpeed;
        float d = Vector2.Distance(transform.position, PlayerManager.instance.player.transform.position);
        if (d <= playerNearbyRadius)
            return moveSpeed * nearbyMoveSpeedMultiplier;
        return moveSpeed;
    }

    //蛋糕虫独立状态机（不使用基类 )
    public CakeInsectStateMachine cakeInsectStateMachine { get; private set; }

    #region States
    public CakeInsectIdleState idleState { get; private set; }
    public CakeInsectMoveState moveState { get; private set; }
    public CakeInsectBattleState battleState { get; private set; }
    public CakeInsectAttackState attackState { get; private set; }
    public CakeInsectDeadState deadState { get; private set; }
    #endregion

    //不创建骷髅等敌人使用的             EnemyStateMachine
    protected override bool UsesBuiltinEnemyStateMachine => false;

    protected override void Awake()
    {
        base.Awake();
        cakeInsectStateMachine = new CakeInsectStateMachine();

        idleState = new CakeInsectIdleState(this, cakeInsectStateMachine, "Idle");
        moveState = new CakeInsectMoveState(this, cakeInsectStateMachine, "Move");
        battleState = new CakeInsectBattleState(this, cakeInsectStateMachine, "Move");
        attackState = new CakeInsectAttackState(this, cakeInsectStateMachine, "Explode");
        deadState = new CakeInsectDeadState(this, cakeInsectStateMachine, "Idle");
    }

    protected override void Start()
    {
        base.Start();
        cakeInsectStateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        cakeInsectStateMachine.currentState.Update();
    }

    public override void AnimationFinishTrigger()
    {
        cakeInsectStateMachine.currentState.AnimationFinishTrigger();
    }

    public override void Die()
    {
        base.Die();
        CakeInsectsKilled++;
        cakeInsectStateMachine.ChangeState(deadState);
        Destroy(gameObject, 0.15f);
    }
}



/*
 
<see cref="EnemyStateMachine"/> 

这是 C# 文档注释中的引用标签，用于在生成的文档中创建指向 EnemyStateMachine 类的超链接。

部分	含义
<see	XML 文档标签，表示“参见”
cref=	属性，表示“代码引用”
"EnemyStateMachine"	被引用的类名或成员名
/>	自闭合标签


   ///        <summary>不创建骷髅等敌人使用的 <see cref="EnemyStateMachine"/>            。</summary>


这是 C# 中的 XML 文档注释，用来给代码添加说明。鼠标悬停在类或方法上时，IDE 会显示这些内容。

逐词拆解
部分	                                 含义
///	                                   XML 文档注释标记
<summary>	                             表示这是“摘要”部分
不创建骷髅等敌人使用的	                  注释的中文说明
<see cref="EnemyStateMachine"/>	         引用 EnemyStateMachine 类，在文档中生成超链接
。</summary>                         	结束标签


 */