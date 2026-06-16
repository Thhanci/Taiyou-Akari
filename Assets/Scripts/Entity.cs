using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 封装(写说明书)/继承（基类/子类）/多态（同一个方法不同使用[public virtual]）
// jumpforce 12->16 attackDistance 1.5->2.5 CM vcam1 1.4->0.2
public class Entity : MonoBehaviour
{
    #region Components
    // anim = GetComponentInChildren<Animator>();
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public EntityFX fx { get; private set; }
    public SpriteRenderer sr { get; private set; }
    public CharacterStats stats { get; private set; }
    public Collider2D cd { get; private set; }
    #endregion

    [Header("Knocked info")]
    [SerializeField] protected Vector2 repelDirection; // 击退速度/击退力度
    [SerializeField] protected float repelDuration;
    protected bool isCurrentlyKnocked;

    [Header("Collision info")]
    public Transform attackHitbox;
    public float attackHitboxRadius;

    // Alt+shift多选行改关键字
    [SerializeField] protected Transform groundDetector;
    // public>protected>private
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected Transform wallDetector;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask whatIsGround;

    // ->dashtime 有初值=1才能冲刺
    public int currentFacingDir { get; private set; } = 1;
    protected bool isFacingRight = true;
    public System.Action onFlipped;

    protected virtual void Awake()
    {
    }

    protected virtual void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = gameObject.GetComponentInChildren<SpriteRenderer>(true);

        // fx=GetComponentInChildren<EntityFX>(); // 赋值：fx = 获取挂在这个对象上的 EntityFX 组件
        fx = gameObject.GetComponent<EntityFX>();
        anim = gameObject.GetComponentInChildren<Animator>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        stats = gameObject.GetComponent<CharacterStats>();
        cd = gameObject.GetComponent<CapsuleCollider2D>();
        if (cd == null)
            cd = gameObject.GetComponent<BoxCollider2D>();
    }

    protected virtual void Update()
    {
    }

    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
    }

    protected virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }

    public virtual void DamageImpact() => StartCoroutine(HitKnockback());

    protected virtual IEnumerator HitKnockback()
    {
        bool notOnGround = !IsGroundDetected(); //Tip:在空中不再被击飞，解决骷髅被烧后持续起飞的问题
        if (notOnGround)
        {
            Debug.Log(notOnGround);
            rb.velocity = Vector2.zero;
        }

        isCurrentlyKnocked = true;
        rb.velocity = new Vector2(repelDirection.x * -currentFacingDir, repelDirection.y);  //设置的方向在 skeleton（script）里(骷髅被击飞就设置骷髅的repel)
        yield return new WaitForSeconds(repelDuration);  //repel  v.击退，驱逐；抵御
        isCurrentlyKnocked = false;
    }

    #region Velocity
    public void SetZeroVelocity()
    {
        if (isCurrentlyKnocked)
            return;
        rb.velocity = Vector2.zero;
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isCurrentlyKnocked)//正在击退（受击硬直)
            return;
        rb.velocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }
    #endregion

    #region Collision
    public virtual bool IsGroundDetected()
    {
        return Physics2D.Raycast(groundDetector.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    public virtual bool IsWallDetected()
    {
        Vector2 wallRayDir = Vector2.right * currentFacingDir;
        return Physics2D.Raycast(wallDetector.position, wallRayDir, wallCheckDistance, whatIsGround);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundDetector.position, new Vector3(groundDetector.position.x, groundDetector.position.y - groundCheckDistance));
        Vector2 wallRayEnd = (Vector2)wallDetector.position + Vector2.right * currentFacingDir * wallCheckDistance;
        Gizmos.DrawLine(wallDetector.position, wallRayEnd);
        Gizmos.DrawWireSphere(attackHitbox.position, attackHitboxRadius);//Sphere     vt. 使……成球形  //Wire  n.金属丝
    }
    #endregion

    #region Flip
    public virtual void Flip()
    {
        currentFacingDir *= -1;
        isFacingRight = !isFacingRight;
        transform.Rotate(0, 180, 0);
        onFlipped?.Invoke();
    }

    // virtual就是让同一个函数名，在不同类里有不同的实现代码！
    public virtual void FlipController(float _x)
    {
        bool needFaceRight = _x > 0 && !isFacingRight;
        bool needFaceLeft = _x < 0 && isFacingRight;
        if (needFaceRight || needFaceLeft)
            Flip();
    }
    #endregion

    public virtual void Die()
    {
        //rb.velocity = new Vector2(0, 0);
    }
}





/*
 默认顺序规则
因素	说明
脚本组件顺序	同一物体上，从上到下执行
物体加载顺序	按 Hierarchy 中物体的先后顺序
预制体实例化顺序	先实例化的先执行

Hierarchy 窗口：
├── Player        ← 第1个执行
├── Enemy         ← 第2个执行
└── Manager       ← 第3个执行

每个物体上的多个脚本：
Player 物体：
├── PlayerMovement ← 先执行
└── PlayerHealth   ← 后执行

1.菜单栏 → Edit → Project Settings
2.选择 Script Execution Order
3.点击 + 添加脚本
4.设置数值（越小越先执行）
 */

/*
 
Unity 引擎
    ↓
第1步：调用所有脚本的 Awake()（所有对象，只执行1次）
    ↓
第2步：调用所有脚本的 Start()（所有对象，只执行1次）
    ↓
第3步：进入游戏循环，每帧执行：
    ├── 调用所有脚本的 Update()（按某种顺序）
    ├── 调用所有脚本的 Update()
    └── ...
    ↓
第4步：重复第3步
 */

/*
方法5：检查是否在别的场景
打开 Project 窗口

在 Assets/Scenes 文件夹下找其他场景文件

双击打开试试

预防措施
操作	说明
经常保存	Ctrl + S 养成习惯
使用版本控制	Git + 定期提交
备份场景	另存为 SceneName_Backup.unity
开启自动保存	Edit → Project Settings → Editor → Auto Save



场景文件里保存了什么scene
内容	说明
物体信息	Hierarchy 里的所有物体（位置、旋转、缩放）
组件数据	挂载的脚本、参数值、材质、动画等
引用关系	物体之间的父子关系、脚本间的引用
场景设置	光照、音效、渲染设置等
 */

/*
 剑击中骷髅，骷髅会反转：估计是跳起来判定了一次地面，由于没接触判定为没路，就反转了，解决方法：enemy_skeleton wall checkdistance 0.4->1
 */


/*
 
前移后移代码块 Tab   shift+Tab

Alt+shift多选行改关键字         按住alt+shift，从左上选中到右下
 */

/*
 Invoke("方法名", 延迟秒数);   //延迟一段时间后调用指定的方法。
 */


/*

回到 Unity

菜单栏 Assets → Open C# Project

这会从头生成解决方案，并自动用“解决方案视图”打开  
 */


/*

在 Hierarchy 中选中要作为触发器的物体

在 Inspector 中找到 Collider 组件（如 Box Collider 2D、Circle Collider 2D 等）

勾选 √ Is Trigger

设置	Is Trigger	               效果
普通碰撞	X 不勾	           物体会挡住玩家，撞上去会停
触发器	√ 勾选	             物体像空气一样穿过，但能触发 OnTriggerEnter2D

 */


/*

Invoke("方法", 时间)	延迟执行一次
InvokeRepeating("方法", 开始时间, 间隔)	重复执行
CancelInvoke("方法")	取消延迟调用
CancelInvoke()	取消所有延迟调用

 */




/*
 



 1. 协程 (Coroutine)

作用
让代码可以“等待”一段时间后再继续执行，不会卡死游戏。


// 1. 定义协程（返回类型必须是 IEnumerator）
IEnumerator MyCoroutine()
{
    Debug.Log("开始");
    yield return new WaitForSeconds(1f);  // 等待1秒
    Debug.Log("1秒后执行");
}

// 2. 启动协程
StartCoroutine(MyCoroutine());

// 3. 停止协程
StopCoroutine(MyCoroutine());


常用等待

| 写法 | 含义 |
|------|------|
| yield return null; | 等待1帧 |
| yield return new WaitForSeconds(1f);| 等待1秒 |
| yield return new WaitForEndOfFrame(); | 等待帧末尾 |
| yield break; | 提前结束 |

实例


// 延迟销毁
IEnumerator DestroyAfter(float seconds)
{
    yield return new WaitForSeconds(seconds);
    Destroy(gameObject);
}

// 使用
StartCoroutine(DestroyAfter(2f));


什么时候用？
- 倒计时
- 延迟销毁
- 渐变色变化
- 逐帧动画


2. 委托 (Delegate)

作用
把方法当成变量存起来，方便以后调用或通知其他脚本。

基本写法


// 1. 声明委托（定义能存什么类型的方法）
public delegate void MyDelegate(string msg);

// 2. 声明委托变量
public MyDelegate onComplete;

// 3. 注册方法
onComplete += ShowMessage;

// 4. 调用委托
onComplete?.Invoke("完成");





// 直接用 Action 不用声明
public Action onHealthChanged;      // 无参数
public Action<int> onDamage;        // 1个int参数
public Func<int, int> onCalculate;  // 1个int参数，返回int


实例


// 血量变化通知血条更新
public class Character : MonoBehaviour
{
    public Action onHealthChanged;
    private int health = 100;
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        onHealthChanged?.Invoke();  // 通知订阅者
    }
}

// 血条脚本订阅
public class HealthBar : MonoBehaviour
{
    void Start()
    {
        Character player = GetComponent<Character>();
        player.onHealthChanged += UpdateUI;
    }
    
    void UpdateUI()
    {
        // 更新血条显示
    }
}


什么时候用？
- 血量变化通知UI
- 技能冷却结束通知
- 转身时通知血条翻转
- 解耦脚本之间的调用


3. 协程 vs 委托

| 特性 | 协程 | 委托 |
|------|------|------|
| 主要作用 | 延时/分步执行 | 事件通知/回调 |
| 能否等待 |  能 | 不能 |
| 启动方式 | StartCoroutine | ?.Invoke() |
| 常用场景 | 倒计时、淡入淡出 | UI更新、技能冷却 |

4. 组合使用示例


// 技能冷却：协程计时 + 委托通知
public class Skill : MonoBehaviour
{
    public Action onCooldownEnd;
    private bool isOnCooldown = false;
    
    public void Use()
    {
        if (isOnCooldown) return;
        isOnCooldown = true;
        StartCoroutine(StartCooldown(2f));
    }
    
    IEnumerator StartCooldown(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isOnCooldown = false;
        onCooldownEnd?.Invoke();  // 通知冷却结束
    }
}

// UI 脚本订阅
skill.onCooldownEnd += () => { button.interactable = true; };


 */


/*
 Layer：控制物理碰撞（谁和谁碰）

Sorting Layer：控制渲染顺序（谁盖住谁）

对比表
特性	Layer	Sorting Layer
主要作用	碰撞检测	显示层级（谁在前）
设置位置	Inspector 顶部	SpriteRenderer 组件里
影响物理	 是	 否
影响渲染	 否	 是
常用场景	玩家和敌人碰撞	背景、角色、UI前后顺序
 */