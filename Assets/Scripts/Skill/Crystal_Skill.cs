using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Crystal 结晶，晶体；水晶；水晶玻璃；（钟表的）石英玻璃保护面，表蒙子
public class Crystal_Skill : Skill
{
    [SerializeField] private float crystalDuration;
    [SerializeField] private GameObject crystalPrefab;
    private GameObject currentCrystal;

    // 水晶幻象 mirage n.海市蜃楼；幻想，妄想
    [Header("Crystal mirage")]
    [SerializeField] private bool cloneInsteadOfCryestal;

    [Header("Explosive crystal")]
    [SerializeField] private bool canExplode;

    [Header("Multi stacking crystal")]
    [SerializeField] private bool canUseMultiStacks;
    [SerializeField] private int amountOfStacks;
    [SerializeField] private float multiStackCooldown;
    [SerializeField] private float useTimeWindow;
    [SerializeField] private List<GameObject> crystalLeft = new List<GameObject>();

    public override void UseSkill()
    {
        base.UseSkill();
        if (CanUseMultiCrystal())
            return;

        if (currentCrystal == null)
        {
            CreateCrystal();
        }
        else
        {
            if (cloneInsteadOfCryestal)
            {
                SkillMananger.instance.clone.CreateClone(currentCrystal.transform, Vector3.zero);
                Destroy(currentCrystal);
            }
            else
            {
                // ?. 是"如果左边不为空，才执行右边"的安全运算符
                // string name = player?.gameObject?.name;
                currentCrystal.gameObject.GetComponent<Crystal_Skill_Controller>()?.FinishCrystal();
            }
        }
    }

    public void CreateCrystal()
    {
        currentCrystal = Instantiate(crystalPrefab, player.transform.position, Quaternion.identity);
        Crystal_Skill_Controller currentCrystalScript = currentCrystal.gameObject.GetComponent<Crystal_Skill_Controller>();
        currentCrystalScript.SetupCrystal(crystalDuration, canExplode, FindClosestEnemy(currentCrystal.transform), player);
    }

    public void CurrentCrystalChooseRandomTarget() =>
        currentCrystal.gameObject.GetComponent<Crystal_Skill_Controller>().ChooseRandomEnemy();

    private bool CanUseMultiCrystal()
    {
        if (canUseMultiStacks)
        {
            // respawn crystal respawn vt.复位 vi.重生 spawn产卵；引发，促生；大量生产
            if (crystalLeft.Count > 0)
            {
                // 给"水晶从满变未满"这个动作设置一个计时器，用于后续的自动装填。
                if (crystalLeft.Count == amountOfStacks)
                    Invoke("ResetAbility", useTimeWindow);
                cooldown = 0;

                GameObject crystalToSpawn = crystalLeft[crystalLeft.Count - 1];
                GameObject newCrystal = Instantiate(crystalToSpawn, player.transform.position, Quaternion.identity);
                crystalLeft.Remove(crystalToSpawn);
                newCrystal.gameObject.GetComponent<Crystal_Skill_Controller>().
                    SetupCrystal(crystalDuration, canExplode, FindClosestEnemy(newCrystal.transform), player);

                if (crystalLeft.Count <= 0)
                {
                    cooldown = multiStackCooldown;
                    RefillCrystal();
                }
                return true;
            }
        }
        return false;
    }

    private void RefillCrystal()
    {
        int deficit = amountOfStacks - crystalLeft.Count;
        while (deficit-- > 0)
            crystalLeft.Add(crystalPrefab);
    }

    // 在给定的时间窗口（useTimeWindow）后，自动为玩家补充所有水晶
    private void ResetAbility()
    {
        if (cooldown > 0)
            return;
        cooldownTimer = multiStackCooldown;
        RefillCrystal();
    }
}
