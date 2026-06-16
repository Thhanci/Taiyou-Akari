using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// 与slide有关，缺少就在下面slider按Alt+enter补齐此行
using UnityEngine.UI;

public class HealthBar_UI : MonoBehaviour
{
    private Entity entity;
    private CharacterStats myStats;
    private RectTransform myTransform;
    private Slider slider;

    private void Start()
    {
        myTransform = gameObject.GetComponent<RectTransform>();
        // tip：因InParent没找到导致报错
        entity = gameObject.GetComponentInParent<Entity>();
        slider = gameObject.GetComponentInChildren<Slider>();
        myStats = gameObject.GetComponentInParent<CharacterStats>();
        entity.onFlipped += FlipUI;   //往委托里加入函数FlipUi  //对应entity 里的Flip()函数
        myStats.onHealthChanged += UpdateHealthUI;
        // 在游戏开始前更新游戏AI
        UpdateHealthUI();
    }

    // private void Update(){ UpdateHealthUI();} // 血条实时更新会影响性能，改用委托（事件）
    private void UpdateHealthUI()
    {
        int cap = myStats.GetMaxHealthValue();
        slider.maxValue = cap; // 如果有订阅
        slider.value = myStats.currentHealth;   // 触发事件，通知所有订阅者
    }

    // 目前：玩家没有这个UI
    private void FlipUI() => myTransform.Rotate(0, 180, 0);   // Entity 40:   public System.Action onFlipped;
                                                              // Entity 117:    Flip()   if (onFlipped != null)   onFlipped();有事件委托onFlipped
    private void OnDisable()   //on disable  当  取消使用时  //当脚本所在的游戏对象被禁用或销毁时，Unity 自动执行 OnDisable()。
    {
        entity.onFlipped -= FlipUI;   //-=   :从事件列表中移除已经注册的方法，防止血条销毁后还被调用。(取消订阅)
        myStats.onHealthChanged -= UpdateHealthUI;
    }
}


/*
 *
血量变化 (DecreaseHealthBy)
    ↓
onHealthChanged?.Invoke()
    ↓
通知所有订阅
    ↓
HealthBar_UI.UpdateHealthUI() 被调用
    ↓
血条 UI 更新显示




 */