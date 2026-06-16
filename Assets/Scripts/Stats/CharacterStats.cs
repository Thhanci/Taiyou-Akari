using UnityEngine;

// edit->project setting -> script execution order ->characterstats 300 HealthBar_UI 400
// 提早这两个代码的执行顺序（Awake）
// stats 统计（statistics）
public class CharacterStats : MonoBehaviour
{
    private EntityFX fx;

    [Header("Major stats")]
    // 1 point increase damage by 1 and crit.power by 1% // strength 又加基伤又加暴击
    public Stat strength; // n.体力，力量
    // 1 point increase evasion by 1% and crit.chance by 1%
    public Stat agility; // n.（动作）敏捷，灵活；（思维）机敏
    // 1 point increase magic damage by 1 and magic resistance by 3
    public Stat intelligence; // n.智力，才智；智能
    // 1 point vitality increases max health by 5 (see GetMaxHealthValue)
    public Stat vitality; // n. 活力，热情；生机，生命力

    [Header("Offensive stats")]
    // 一个 stat 类 damage 下有多种属性 base value, other value 扩展 Stat 类
    public Stat damage;
    // crit n.暴击 // 暴击率
    public Stat critChance;
    // default value 150%
    public Stat critpower;

    [Header("Defensive stats")]
    // 最大生命值属性
    public Stat maxHealth;
    // armor n.盔甲，甲胄；装甲，防御
    public Stat armor;
    // evasion n.逃脱，躲避；逃避手段，逃避方法；遁词，借口
    public Stat evasion;
    // 法抗 // resistance n.反对，抵制；抵抗，反抗；
    public Stat magicResistance;

    [Header("Magic stats")]
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightingDamage;

    // Ignited 点燃 // does damage over time
    public bool isIgnited;
    // 使变冷 // reduce armor by 20%
    public bool isChilled;
    // 使受电击 震惊的 // reduce accuracy by 20%
    public bool isShocked;

    [SerializeField] private float ailmentsDuration = 4;//dot持续时间  //Damage Over Time 
    private float ignitedTimer;
    private float chilledTimer;
    private float shockedTimer;
    private float igniteDamageCooldown = .3f;//法伤间隔
    private float igniteDamagerTimer;
    private int igniteDamage;
    [SerializeField] private GameObject shockStrikePrefab;
    private int shockDamage;

    public int currentHealth;
    public System.Action onHealthChanged;//Tip:使用系统时间，委托，更新血条
    protected bool isDead;

    // 缓存上一帧的「有效最大生命」= maxHealth + vitality×5；变化时对 currentHealth 按比例缩放（活力/最大生命修饰在 Stat 上改时会触发）
    private int lastEffectiveMaxHealth = -1;

    protected virtual void Start()
    {
        critpower.SetDefaultValue(150);
        damage.SetMinFinalValue(1);
        maxHealth.SetMinFinalValue(1);
        fireDamage.SetElementMultiplierMode(true);
        iceDamage.SetElementMultiplierMode(true);
        lightingDamage.SetElementMultiplierMode(true);
        // 初始化当前血量，并与「有效最大生命」缓存对齐，避免首帧 LateUpdate 误缩放
        currentHealth = GetMaxHealthValue();
        lastEffectiveMaxHealth = GetMaxHealthValue();
        fx = gameObject.GetComponent<EntityFX>();
    }

    protected virtual void Update()
    {
        ignitedTimer -= Time.deltaTime;//dot持续时间
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;
        igniteDamagerTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;
        if (chilledTimer < 0)
            isChilled = false;
        if (shockedTimer < 0)
            isShocked = false;

        if (isIgnited)
            ApplyIgniteDamage();
    }

    // 放在 LateUpdate：同一帧内若多次改 Stat，只在帧末对齐一次血量比例
    protected virtual void LateUpdate()
    {
        ReconcileCurrentHealthWithEffectiveMax();
    }

    // maxHealth 或 vitality 变化 → 有效上限变 → currentHealth 按 oldMax/newMax 等比缩放，向下取整并限制在 [1, 新上限]
    private void ReconcileCurrentHealthWithEffectiveMax()
    {
        int newMax = GetMaxHealthValue();
        if (lastEffectiveMaxHealth < 0)
        {
            lastEffectiveMaxHealth = newMax;
            return;
        }

        if (newMax == lastEffectiveMaxHealth)
            return;

        int oldMax = Mathf.Max(1, lastEffectiveMaxHealth);
        float scaled = currentHealth * (newMax / (float)oldMax);
        currentHealth = Mathf.FloorToInt(scaled);
        currentHealth = Mathf.Clamp(currentHealth, 1, newMax);
        lastEffectiveMaxHealth = newMax;
        onHealthChanged?.Invoke();
    }

    public virtual void DoDamage(CharacterStats _targetStats)
    {
        DoDamage(_targetStats, 1f); // 无倍率：等价于旧版物伤公式
    }

    // damageMultiplier：先乘在 (damage+力量) 上，向下取整且至少 1，再走暴击与护甲（飞剑等会传入小于 1 的倍率）
    public virtual void DoDamage(CharacterStats _targetStats, float damageMultiplier)
    {
        if (TargetCanAvoidAttack(_targetStats))
            return;

        float baseSum = damage.GetValue() + strength.GetValue();
        int totalDamage = Mathf.FloorToInt(baseSum * damageMultiplier);
        if (totalDamage < 1)
            totalDamage = 1;

        if (CanCrit())
        {
            totalDamage = CalculateCriticalDamage(totalDamage);
        }

        totalDamage = CheckTargetArmor(_targetStats, totalDamage);
        // 物伤
        _targetStats.TakeDamage(totalDamage);
    }

    #region Magical damage and ailments
    // 判断法伤类型
    public virtual void DoMagicalDamage(CharacterStats _targetStats)
    {
        //_targetStats.GetComponent<Entity>().SetZeroVelocity();//Tip:在空中不再被击飞，解决骷髅被烧后持续起飞的问题,设置gravity就行，碰撞体问题(水晶给骷髅向上的力导致起飞)。

        int _fireDamage = fireDamage.GetValue();
        int _iceDamage = iceDamage.GetValue();
        int _lightingDamage = lightingDamage.GetValue();
        int totalMagicalDamage = _fireDamage + _iceDamage + _lightingDamage + intelligence.GetValue();

        totalMagicalDamage = CheckTargetResistance(_targetStats, totalMagicalDamage);
        _targetStats.TakeDamage(totalMagicalDamage);

        // 3 个 0，没有魔法伤害，下面 while 死循环
        if (Mathf.Max(_fireDamage, _iceDamage, _lightingDamage) <= 0)
            return;

        AttemptyToApplyAilments(_targetStats, _fireDamage, _iceDamage, _lightingDamage);
    }

    private void AttemptyToApplyAilments(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightingDamage)
    {
        bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightingDamage;
        bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightingDamage;
        bool canApplyShock = _lightingDamage > _fireDamage && _lightingDamage > _iceDamage;

        // 3 个 0，没有魔法伤害，while 会陷入死循环
        while (!canApplyIgnite && !canApplyChill && !canApplyShock)
        {
            if (Random.value < .5f && _fireDamage > 0)
            {
                canApplyIgnite = true;
                _targetStats.ApplyAliments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < .5f && _iceDamage > 0)
            {
                canApplyChill = true;
                _targetStats.ApplyAliments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < .5f && _lightingDamage > 0)
            {
                canApplyShock = true;
                _targetStats.ApplyAliments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
        }

        if (canApplyIgnite)
            _targetStats.SetupIgniteDamage(Mathf.RoundToInt(_fireDamage * .2f));
        if (canApplyShock)
            _targetStats.SetupShockStrikeDamage(Mathf.RoundToInt(_lightingDamage * .1f));
        _targetStats.ApplyAliments(canApplyIgnite, canApplyChill, canApplyShock);
    }

    public void ApplyAliments(bool _ignite, bool _chill, bool _shock)
    {
        // 只有当前没有任何状态时，才能应用新状态
        // 不允许叠加状态
        bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
        bool canApplyChill = !isIgnited && !isChilled && !isShocked;
        bool canApplyShock = !isIgnited && !isChilled;

        if (_ignite && canApplyIgnite)
        {
            isIgnited = _ignite;
            ignitedTimer = ailmentsDuration;
            fx.IgniteFxFor(ailmentsDuration);
        }

        if (_chill && canApplyChill)
        {
            isChilled = _chill;
            chilledTimer = ailmentsDuration;
            float slowPercentage = .2f; // 速度降低 20%(slowPercentage %)
            // Tip: 由于 player 有 sprite renderer，而其下的 animator 也有 sprite renderer，
            // 故而删除 player 里的 sprite renderer，2 个 sprite renderer 导致了玩家寒冷时不变色
            gameObject.GetComponent<Entity>().SlowEntityBy(slowPercentage, ailmentsDuration);
            fx.ChillFxFor(ailmentsDuration);

            GameObject audioGo = GameObject.FindGameObjectWithTag("Audio");
            if (audioGo != null)
            {
                AudioController audioController = audioGo.GetComponent<AudioController>();
                if (audioController != null)
                    audioController.ChillSfxForDuration(ailmentsDuration);
            }
        }

        if (_shock && canApplyShock)
        {
            // 玩家被感电,变黄，连锁闪电
            if (gameObject.GetComponent<Player>() != null)
            {
                ApplyShock(_shock);
            }
            else if (isShocked)
            {
                ApplyShock(_shock);
            }
            else
            {
                HitNearestTargetWithShockStrike();
            }
        }
    }

    public void ApplyShock(bool _shock)
    {
        if (isShocked)
            return;
        isShocked = _shock;
        shockedTimer = ailmentsDuration;
        fx.ShockFxFor(ailmentsDuration);
    }

    private void HitNearestTargetWithShockStrike()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 25);
        float nearest = Mathf.Infinity;
        Transform pick = null;

        foreach (var hit in hits)
        {
            if (hit.gameObject.GetComponent<Enemy>() != null && Vector2.Distance(transform.position, hit.transform.position) > 1)
            {
                // 计算两个点之间的距离。
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < nearest)
                {
                    nearest = dist;
                    pick = hit.transform;
                }
            }

            // 如果附近没有敌人，自己（敌人）生成的闪电就打自己
            // Remove this to disable shock strike on shocked targets
            if (pick == null)
                pick = transform;
        }

        if (pick != null)
        {
            GameObject strike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);
            strike.gameObject.GetComponent<ShockStrikeController>().Setup(shockDamage, pick.gameObject.GetComponent<CharacterStats>());
        }
    }

    private void ApplyIgniteDamage()  //火焰伤害  //持续伤害ailmentsDuration = 4秒   每igniteDamageCooldown = .3f扣一次
    {
        if (isDead)
            return;

        if (igniteDamagerTimer < 0 && isIgnited)
        {
            DecreaseHealthBy(igniteDamage);
            if (currentHealth < 0 && !isDead)
                Die();
            igniteDamagerTimer = igniteDamageCooldown;//private float igniteDamageCooldown = .3f;//法伤间隔   //[SerializeField] private float ailmentsDuration = 4;
        }
    }

    public void SetupIgniteDamage(int _damage) => igniteDamage = _damage;
    public void SetupShockStrikeDamage(int _damage) => shockDamage = _damage;
    #endregion

    public virtual void TakeDamage(int _damage)
    {
        if (isDead)
            return;
        DecreaseHealthBy(_damage);
        gameObject.GetComponent<Entity>().DamageImpact();
        fx.PlayFlashFx();
        if (currentHealth <= 0 && !isDead)
            Die();
    }

    protected virtual void DecreaseHealthBy(int _damage)
    {
        currentHealth -= _damage;
        onHealthChanged?.Invoke();
    }

    protected virtual void Die()
    {
        if (isDead)
            return;
        isDead = true;
    }

    #region Stat calculations
    private int CheckTargetArmor(CharacterStats _targetStats, int totalDamage)
    {
        if (_targetStats.isChilled)
            totalDamage -= Mathf.RoundToInt(_targetStats.armor.GetValue() * .8f);
        else
            totalDamage -= _targetStats.armor.GetValue();
        // Mathf.Clamp(数值, 最小值, 最大值); 把数值限制在最小值和最大值之间。
        totalDamage = Mathf.Clamp(totalDamage, 0, int.MaxValue);
        return totalDamage;
    }

    private int CheckTargetResistance(CharacterStats _targetStats, int totalMagicalDamage)
    {
        totalMagicalDamage -= _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue() * 3);
        totalMagicalDamage = Mathf.Clamp(totalMagicalDamage, 0, int.MaxValue);
        return totalMagicalDamage;
    }

    private bool TargetCanAvoidAttack(CharacterStats _targetStats)
    {
        // 总闪避值
        int totalEvasion = _targetStats.evasion.GetValue() + _targetStats.agility.GetValue();
        // 降低命中率 = 增加闪避率
        if (isShocked)
            totalEvasion += 20;
        if (Random.Range(0, 100) < totalEvasion)
        {
            return true;
        }
        return false;
    }

    private bool CanCrit()
    {
        // Critical adj.批判的 // 暴击率加上敏捷能力的暴击率
        int totalCriticalChance = critChance.GetValue() + agility.GetValue();
        if (Random.Range(0, 100) <= totalCriticalChance)
        {
            return true;
        }
        return false;
    }

    private int CalculateCriticalDamage(int _damage)
    {
        // 暴击伤害倍率
        float totalCritPower = (critpower.GetValue() + strength.GetValue()) * .01f;
        // 暴击伤害
        float critDamage = _damage * totalCritPower;
        // Mathf.RoundToInt() 把一个浮点数四舍五入转换成整数。
        return Mathf.RoundToInt(critDamage);
    }

    public int GetMaxHealthValue()
    {
        int v = maxHealth.GetValue() + vitality.GetValue() * 5;
        return Mathf.Max(1, v);
    }

    public void ClearAllStatModifiers()
    {
        strength.ClearModifiers();
        agility.ClearModifiers();
        intelligence.ClearModifiers();
        vitality.ClearModifiers();
        damage.ClearModifiers();
        critChance.ClearModifiers();
        critpower.ClearModifiers();
        maxHealth.ClearModifiers();
        armor.ClearModifiers();
        evasion.ClearModifiers();
        magicResistance.ClearModifiers();
        fireDamage.ClearModifiers();
        iceDamage.ClearModifiers();
        lightingDamage.ClearModifiers();
    }

    protected void ResetAliveStateAfterRespawn()
    {
        isDead = false;
        isIgnited = false;
        isChilled = false;
        isShocked = false;
        ignitedTimer = chilledTimer = shockedTimer = 0f;
        igniteDamagerTimer = 0f;
        currentHealth = GetMaxHealthValue();
        lastEffectiveMaxHealth = GetMaxHealthValue();
        onHealthChanged?.Invoke();
    }
    #endregion
}


/*
 CancelInvoke(nameof(ChillSfxTick));
//           ↑
//    返回 "ChillSfxTick" 这个字符串
等价于：
CancelInvoke("ChillSfxTick");



写法	                          问题
CancelInvoke("ChillSfxTick")	字符串写错不会报错，运行时才发现
CancelInvoke(nameof(ChillSfxTick))	写错时编译就报错，安全
 */