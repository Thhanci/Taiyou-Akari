using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    [SerializeField] protected float cooldown;
    protected float cooldownTimer;
    protected Player player;

    protected virtual void Start()
    {
        player = PlayerManager.instance.player;
    }

    protected virtual void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }

    public virtual bool CanUseSkill()
    {
        if (cooldownTimer >= 0)
            return false;
        UseSkill();
        cooldownTimer = cooldown;
        return true;
    }

    public virtual void UseSkill()
    {
    }

    // 雷达范围25扫描，找到最近的敌人。
    protected virtual Transform FindClosestEnemy(Transform _checkTransform)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_checkTransform.position, 25);
        float bestDist = Mathf.Infinity;
        Transform best = null;
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider2D col = colliders[i];
            if (col.gameObject.GetComponent<Enemy>() == null)
                continue;
            // 计算两个点之间的距离。
            float d = Vector2.Distance(_checkTransform.position, col.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = col.transform;
            }
        }
        return best;
    }
}
