using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;

    protected override void Start()
    {
        base.Start();
        enemy = gameObject.GetComponent<Enemy>();
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);

        Enemy e = enemy != null ? enemy : gameObject.GetComponent<Enemy>();
        GameObject audioGo = GameObject.FindGameObjectWithTag("Audio");
        if (audioGo == null)
            return;

        AudioController audioController = audioGo.GetComponent<AudioController>();
        if (audioController == null)
            return;

        if (e is Enemy_Skeleton)
            audioController.PlayRandomSkeletonHurtSfx();
        else if (e is Enemy_CakeInsect)
            audioController.PlayRandomCakeInsectHurtSfx();
    }

    protected override void Die()
    {
        if (isDead)
            return;
        base.Die();
        PlayerStats ps = Object.FindObjectOfType<PlayerStats>();
        if (ps != null)
            ps.RandomAttributeGrowthOnEnemyKill();
        enemy.Die();
    }
}
