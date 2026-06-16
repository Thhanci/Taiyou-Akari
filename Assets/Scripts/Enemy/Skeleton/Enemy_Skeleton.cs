using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Skeleton : Enemy
{
    public static int SkeletonsKilled { get; private set; }

    #region States
    public SkeletonIdleState idleState { get; private set; }
    public SkeletonMoveState moveState { get; private set; }
    public SkeletonBattleState battleState { get; private set; }
    public SkeletonAttackState attackState { get; private set; }
    public SkeletonStunnedState stunnedState { get; private set; }
    public SkeletonDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        idleState = new SkeletonIdleState(this, stateMachine, "Idle", this);//创建骷髅敌人的“待机状态”对象，并告诉这个状态：控制哪个敌人、用哪个状态机、播放哪个动画(用于unity里animator里parameter)。
        moveState = new SkeletonMoveState(this, stateMachine, "Move", this);//第一个this：Enemy_Skeleton 继承自 Enemy，所以这个实例 同时也是 Enemy，可以传给形参类型为 Enemy 的构造函数。这在 C# 里叫 里氏替换：子类实例可以当作父类用。
        battleState = new SkeletonBattleState(this, stateMachine, "Move", this);
        attackState = new SkeletonAttackState(this, stateMachine, "Attack", this);
        stunnedState = new SkeletonStunnedState(this, stateMachine, "Stunned", this);
        deadState = new SkeletonDeadState(this, stateMachine, "Idle", this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        /*
         if (Input.GetKeyDown(KeyCode.U))
        {
            stateMachine.ChangeState(stunnedState);
        }
        */
    }

    // 父类负责"判断能不能晕"，子类负责"判断完如果能让敌人晕就执行晕的逻辑"！
    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            stateMachine.ChangeState(stunnedState);
            return true;
        }
        return false;
    }

    public override void Die()
    {
        base.Die();
        SkeletonsKilled++;
        stateMachine.ChangeState(deadState);
        Destroy(gameObject, 0.15f);
    }
}



/*

idleState = new SkeletonIdleState(this, stateMachine, "Idle", this);


第一个参数需要的是 “一个 Enemy 类型的对象引用”，不是类型名本身。

为什么写 this
在 Enemy_CakeInsect 里，this 表示 当前这个蛋糕虫实例。
Enemy_CakeInsect 继承自 Enemy，所以这个实例 同时也是 Enemy，可以传给形参类型为 Enemy 的构造函数。这在 C# 里叫 里氏替换：子类实例可以当作父类用。

EnemyState 的构造函数大概是这样：

public EnemyState(Enemy _enemyBase, ...)
{
    enemyBase = _enemyBase;  // 要存的是“具体敌人对象”
}
这里要的是 内存里的那个敌人 GameObject 上的脚本实例，所以必须传引用，例如 this。

为什么不能写 Enemy
Enemy 是 类型（class 的名字），不是变量，没有“当前敌人”的含义。你不能写：

new CakeInsectIdleState(Enemy, ...)  // 错误：Enemy 不是值
若你写别的，例如 new Enemy()，那是 新建另一个 Enemy 实例，和场景里挂着的蛋糕虫不是同一个对象，状态机就全错了。

小结
写法	含义
第一个 this
把 当前蛋糕虫 当作 Enemy 交给基类状态用
第四个 this
把 当前蛋糕虫 当作 Enemy_CakeInsect 交给子类状态用
两个都是同一个对象，只是 C# 里 同一个引用 可以按不同参数类型被理解成“父类视角”和“子类视角”。







this 不是“类”本身，也不是“类名 Enemy_CakeInsect 这个词”。

可以分开记三件事：

概念	                      是什么
类 Enemy_CakeInsect        写在 .cs 里的模板 / 图纸（类型），全局只有这一份定义。
this                    根据这张图纸造出来的某一个具体对象（实例），也就是当前 GameObject 上挂着的那个 Enemy_CakeInsect 组件。
类型                        在 Enemy_CakeInsect 类里面写 this 时，它的编译期类型是 Enemy_CakeInsect，表示“这是 Enemy_CakeInsect 的一个实例”。


所以：

说“this 的类型是 Enemy_CakeInsect”是对的（指变量的类型）。
说“this 就是类 Enemy_CakeInsect”不对——类是图纸，this 是按图纸造出来的那一个物体。
场景里放 3 个蛋糕虫，就有 3 个 Enemy_CakeInsect 实例；每个实例在自己的 Awake 里，this 都指向自己那一个，不是另外两个。
 */