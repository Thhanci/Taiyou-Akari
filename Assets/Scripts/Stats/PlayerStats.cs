using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    // 周目/世界线计数：每次从初始点复活后 +1，并在传送回出生点后打印日志
    public static int worldLine = 1;

    // 死亡动画播放完毕后再传送回出生点的等待时间（秒）
    private const float RespawnDelayAfterDeath = 5f;

    private Player player;

    private void Awake()
    {
        // 进场景时当前周目（复活后会在协程里再打一次日志）
        Debug.Log($"WorldLine: {worldLine}");
    }

    protected override void Start()
    {
        base.Start();
        player = gameObject.GetComponent<Player>();
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    // 任意敌人死亡：随机强化一项属性（元素走乘区，其它走整数 modifier）//肉鸽要素
    public void RandomAttributeGrowthOnEnemyKill()//肉鸽要素1：随机成长
    {
        Stat[] pool =
        {
            strength, agility, intelligence, vitality,
            damage, critChance, critpower,
            maxHealth, armor, evasion, magicResistance,
            fireDamage, iceDamage, lightingDamage
        };
        Stat picked = pool[Random.Range(0, pool.Length)];
        if (picked == fireDamage || picked == iceDamage || picked == lightingDamage)
            picked.AddElementMultiplier(Random.Range(0.7f, 2.0f));
        else
        {
            int delta = Random.value < 0.5f
                ? Random.Range(0, 21)
                : -Random.Range(0, 6);
            picked.AddModifier(delta);
        }
    }

    protected override void Die()
    {
        if (isDead)
            return;
        base.Die(); // isDead=true，TakeDamage 等不再扣血
        player.Die(); // 切 PlayerDeadState，播死亡动画
        StartCoroutine(CoRespawnAfterDeathDelay());
    }

    // 延迟复活：清局内随机加成 → 回满血与状态 → 传送初始点 → 周目+1 并打印
    private IEnumerator CoRespawnAfterDeathDelay()  //肉鸽要素2：死亡重置
    {
        yield return new WaitForSeconds(RespawnDelayAfterDeath);
        ClearAllStatModifiers();
        ResetAliveStateAfterRespawn();
        player.ResetAtHome();
        worldLine++;
        Debug.Log($"WorldLine: {worldLine}");
    }
}
