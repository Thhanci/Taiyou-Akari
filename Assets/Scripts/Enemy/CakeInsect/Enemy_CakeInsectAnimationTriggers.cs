using UnityEngine;

public class Enemy_CakeInsectAnimationTriggers : MonoBehaviour
{
    private Enemy_CakeInsect enemy => GetComponentInParent<Enemy_CakeInsect>();

    private void AnimationTrigger()
    {
        enemy.AnimationFinishTrigger();
    }


    private void AttackTrigger()
    {
    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
