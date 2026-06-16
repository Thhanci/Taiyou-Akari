using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 让自定义的类或结构体可以在 Unity 的 Inspector 窗口中显示和编辑。
[System.Serializable]
// 统一管理属性值 // 封装 = 把复杂的东西装进一个黑盒子里，只给你留几个简单的按钮。
// 把数据（变量）和操作（方法）打包在一起，并隐藏内部细节，只暴露必要的接口。
public class Stat
{
    [SerializeField] private int baseValue;
    // modifier n.修饰语，修饰成分；更改者，改型者；（遗传）修饰基因
    public List<int> modifiers;

    // 火/冰/雷：叠乘系数列表（与 modifiers 二选一参与计算）
    private bool elementMultiplierMode;
    public List<float> elementMultipliers;

    // 最终值下限：默认 0；damage / maxHealth 等在 CharacterStats 里设为 1。
    private int minFinalValue;

    public void SetMinFinalValue(int _min) => minFinalValue = _min;

    public void SetElementMultiplierMode(bool on) => elementMultiplierMode = on;

    // 封装的好处：改内部逻辑，外部代码不用动。
    public int GetValue()
    {
        if (elementMultiplierMode)
        {
            if (elementMultipliers == null)
                elementMultipliers = new List<float>();
            float product = baseValue;
            for (int i = 0; i < elementMultipliers.Count; i++)
                product *= elementMultipliers[i];
            int floored = Mathf.FloorToInt(product);
            return Mathf.Max(minFinalValue, floored);
        }

        if (modifiers == null)
            modifiers = new List<int>();
        int sum = baseValue;
        for (int i = 0; i < modifiers.Count; i++)
            sum += modifiers[i];
        return Mathf.Max(minFinalValue, sum);
    }

    public void SetDefaultValue(int _value)
    {
        baseValue = _value;
    }

    public void AddModifier(int _modifier)
    {
        if (modifiers == null)
            modifiers = new List<int>();
        modifiers.Add(_modifier);
    }

    public void AddElementMultiplier(float _multiplier)
    {
        if (!elementMultiplierMode)
            return;
        if (elementMultipliers == null)
            elementMultipliers = new List<float>();
        elementMultipliers.Add(_multiplier);
    }

    public void RemoveModifier(int _modifier)
    {
        modifiers.Remove(_modifier);
    }

    public void ClearModifiers()
    {
        if (modifiers != null)
            modifiers.Clear();
        if (elementMultipliers != null)
            elementMultipliers.Clear();
    }
}
