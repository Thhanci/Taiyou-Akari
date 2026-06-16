using UnityEngine;

public class CakeInsectAttackState : CakeInsectState
{
    private Vector3 initialScale;
    private Color initialColor;
    private float scaleMultiplier;
    private float currentAlpha;
    private bool isFading;
    private bool hasDamagedPlayerThisAttack;

    AudioController audioController;

    public CakeInsectAttackState(Enemy_CakeInsect owner, CakeInsectStateMachine machine, string animBoolName) : base(owner, machine, animBoolName)
    {
    }

    /*
    void Start()//不写访问修饰符时，方法默认是 private
    {
        audioController = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioController>();//Tip:  FindGameObjectWithTag与FindGameObjectsWithTag  差一个s，单复数的差别
    }
    */

    public override void Enter()
    {
        base.Enter();

        audioController = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioController>();//Tip:  FindGameObjectWithTag与FindGameObjectsWithTag  差一个s，单复数的差别

        initialScale = enemy.transform.localScale;
        initialColor = enemy.sr.color;
        scaleMultiplier = 1f;
        currentAlpha = initialColor.a;
        isFading = false;
        hasDamagedPlayerThisAttack = false;

        enemy.SetZeroVelocity();
        enemy.lastTimeAttacked = Time.time;
        enemy.anim.enabled = false;

        //播放音效
        if (audioController != null)
            audioController.PlayExplodeSfx();

    }

    public override void Exit()
    {
        enemy.anim.enabled = true;
        base.Exit();
        enemy.lastTimeAttacked = Time.time;
    }

    public override void Update()
    {
        base.Update();
        enemy.SetZeroVelocity();

        if (!isFading)
        {
            float grow = enemy.GrowSpeed;
            scaleMultiplier = Mathf.MoveTowards(scaleMultiplier, 3f, Time.deltaTime * grow);
            enemy.transform.localScale = initialScale * scaleMultiplier;

            float t = Mathf.InverseLerp(1f, 3f, scaleMultiplier);
            Color c = enemy.sr.color;
            c.r = initialColor.r;
            c.g = Mathf.Lerp(initialColor.g, 116f / 255f, t);
            c.b = Mathf.Lerp(initialColor.b, 0f, t);
            c.a = currentAlpha;
            enemy.sr.color = c;

            if (scaleMultiplier >= 3f - 1e-4f)
                isFading = true;
        }
        else
        {
            // 仅在放大到最大（进入淡出）之后才尝试造成伤害
            TryDamagePlayerExplosionHitbox();

            float fade = enemy.FadeSpeed;
            currentAlpha = Mathf.MoveTowards(currentAlpha, 0f, Time.deltaTime * fade);
            Color c = enemy.sr.color;
            c.a = currentAlpha;
            enemy.sr.color = c;

            if (currentAlpha <= 0f)                 //Tip:蛋糕虫自爆，也为其添加属性
            {
                // 自爆不走 EnemyStats.Die，这里补一次与「敌人死亡」相同的随机属性加成
                PlayerStats ps = Object.FindObjectOfType<PlayerStats>();
                if (ps != null)
                    ps.RandomAttributeGrowthOnEnemyKill();    //  Attribute   n.属性，特质；标志，象征；定语
                Object.Destroy(enemy.gameObject);
            }
        }
    }

    private void TryDamagePlayerExplosionHitbox()
    {
        if (hasDamagedPlayerThisAttack || !Enemy.IsPlayerAliveForEnemyAttacks())
            return;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(enemy.attackHitbox.position, enemy.attackHitboxRadius))
        {
            if (hit.GetComponent<Player>() == null)
                continue;
            PlayerStats target = hit.GetComponent<PlayerStats>();
            if (target == null)
                continue;
            enemy.stats.DoDamage(target);
            enemy.stats.DoMagicalDamage(target);
            hasDamagedPlayerThisAttack = true;
            break;
        }
    }
}



/*
 
只有挂在物体上的 MonoBehaviour 上的 Start()，Unity 才会自动调用。  Start() 如果在状态类里，往往不会跑。

1. Start() 执行时间
void Start() 是 MonoBehaviour 的生命周期：

脚本要 public class Xxx : MonoBehaviour
挂在 场景里的某个 GameObject 上
→ Unity 会在第一帧前自动调用一次 Start()。
所以 audioController = Find... 写在真正的组件脚本（例如挂在玩家、敌人上的脚本）的 Start() 里是可以的。

2. 
像 PlayerPrimaryAttackState、EnemyState 这类：

一般是 class PlayerPrimaryAttackState : PlayerState，不是 MonoBehaviour
Unity 不会去调 它们的 Start()


void Start() { audioController = ...; }
在状态类里等于普通私有方法，没人调用它，audioController 就一直是 null，后面在 Enter() 里一用就空引用。

所以 这个类上的 Start 根本不会被 Unity 执行。

3. 
Enter() 是你们自己状态机约定的：切到某个状态时手动调用 currentState.Enter()。

所以 Enter() 一定会被执行（只要进了这个状态），在里面赋值 audioController 就有效。

4. 想「只找一次 Audio」可以怎么做？
做法	说明
Player（MonoBehaviour）的 Start() 里找一次，缓存给状态用
推荐
状态里 static AudioController 第一次 Enter 时加载
也行
继续在 Enter() 里每次 Find
能跑，略浪费
 Unity 只认组件上的 Start；状态类上的 Start 不会被自动调用；Enter 是状态机在调。
 */