using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="ComboConfig",menuName ="SO/Combat/ComboConfig")]
public class ComboConfig : ScriptableObject
{
    [Header("基础数据")]
    public string ComboName;
    public float ColdTime;

    [Header("交互数据")]
    public ComboInteractionConfig[] ComboInteractionConfig;

    [Header("打击检测数据")]
    public AttackDetectionConfig[] AttackDetectionConfig;

    [Header("打击感数据")]
    public AttackFeedbackConfig[] AttackFeedbackConfig;

    [Header("特效数据")]
    public FXConfig[] FXConfig;

    [Header("音效数据")]
    public SFXConfig[] SFXConfig;

    [Header("自身位移补偿数据")]
    public MoveOffsetConfig[] SelfMoveOffsetConfig;

    [Header("目标位移补偿数据")]
    public MoveOffsetConfig[] TargetMoveOffsetConfig;
}

[Serializable]
public class ComboInteractionConfig
{
    public string HitName;
    public string Hit_AirName;
    //攻击类型
    public Weapon Weapon;
    //攻击力度
    public AttackForce AttackForce;

    public int Damage;
}

[Serializable]
public class AttackDetectionConfig
{
    public float StartTime;
    public Vector3 Position;
    public Vector3 Rotation;
    public Vector3 Scale;
}

[Serializable]
public class FXConfig
{
    public float StartTime;
    public GameObject FXObj;
    public Vector3 Position;
    public Vector3 Rotation;
    public Vector3 Scale;
}

[Serializable]
public class SFXConfig
{
    public float StartTime;
    public AudioClip AudioClip;
    public float Volume;
    public float Duration;
}

[Serializable]
public class AttackFeedbackConfig
{
    //屏幕震动
    public float Strength;
    public float Frequency;
    public float Duration;
}

[Serializable]
public class MoveOffsetConfig
{
    public float StartTime;
    public AnimationCurve AnimationCurve;
    public MoveOffsetDirection MoveOffsetDirection;
    public float Scale;
    public float Duration;
}




