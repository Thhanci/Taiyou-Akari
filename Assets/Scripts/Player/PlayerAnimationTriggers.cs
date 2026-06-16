using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    // private 人类 一个人 => GetComponentInParent<人类>();
    private Player player => gameObject.GetComponentInParent<Player>();

    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        // 是OverlapCircleAll而不是OverCircle
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackHitbox.position, player.attackHitboxRadius);
        foreach (var hit in colliders)
        {
            if (hit.gameObject.GetComponent<Enemy>() != null)
            {
                EnemyStats _target = hit.gameObject.GetComponent<EnemyStats>();
                player.stats.DoDamage(_target);
                player.AddMagicAttack(_target, player.addMagicAttackChance);
            }
        }
    }

    private void ThrowSword()
    {
        SkillMananger.instance.sword.CreateSword();
    }
}
