using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    // 单例 静态变量
    public static PlayerManager instance;
    // 定义类，在hierarchy下拖拽赋值
    public Player player;

    // 游戏对象被创建时第一个执行的函数
    private void Awake()
    {
        // Awake只执行一次，在运行前，instance获得第一个gameObject（hierarchy下），多了就销毁
        if (instance == null)
        {
            instance = this;
            return;
        }
        // 这个instance单例为PlayerManager，多了的单例PlayerManager销毁
        Destroy(instance.gameObject);
    }
}