using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// public = 整个 Assets 文件夹里的脚本都能访问（同一个 Unity 项目内）
public class SkillMananger : MonoBehaviour
{
    public static SkillMananger instance;
    public Dash_Skill dash { get; private set; }
    public Clone_Skill clone { get; private set; }
    public Sword_Skill sword { get; private set; }
    public Crystal_Skill crystal { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            return;
        }
        Destroy(instance.gameObject);
    }

    private void Start()
    {
        dash = gameObject.GetComponent<Dash_Skill>();
        clone = gameObject.GetComponent<Clone_Skill>();
        sword = gameObject.GetComponent<Sword_Skill>();
        crystal = gameObject.GetComponent<Crystal_Skill>();
    }
}
