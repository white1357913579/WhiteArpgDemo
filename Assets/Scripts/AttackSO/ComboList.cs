using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ComboList", menuName = "SO/Combat/ComboList")]
public class ComboList : ScriptableObject
{
    [SerializeField] private ComboConfig[] _comboList;

    public int TryGetComboListCount()
    {
        return _comboList.Length;
    }

    public string TryGetComboName(int comboIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        return _comboList[comboIndex].ComboName;
    }

    public float TryGetColdTime(int comboIndex)
    {
        if (comboIndex >= _comboList.Length)
            return 0;

        return _comboList[comboIndex].ColdTime;
    }

    public ComboInteractionConfig TryGetComboInteractionConfig(int comboIndex,int eventIndex)
    {
        if(comboIndex >= _comboList.Length)
            return null;

        if(eventIndex >= _comboList[comboIndex].ComboInteractionConfig.Length)
            return null;

        return _comboList[comboIndex].ComboInteractionConfig[eventIndex];
    }

    public AttackDetectionConfig TryGetAttackDetectionConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].AttackDetectionConfig.Length)
            return null;

        return _comboList[comboIndex].AttackDetectionConfig[eventIndex];
    }

    public AttackFeedbackConfig TryGetAttackFeedbackConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].AttackFeedbackConfig.Length)
            return null;

        return _comboList[comboIndex].AttackFeedbackConfig[eventIndex];
    }

    public FXConfig TryGetFXConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].FXConfig.Length)
            return null;

        return _comboList[comboIndex].FXConfig[eventIndex];
    }

    public SFXConfig TryGetSFXConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].SFXConfig.Length)
            return null;

        return _comboList[comboIndex].SFXConfig[eventIndex];
    }

    public MoveOffsetConfig TryGetSelfMoveOffsetConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].SelfMoveOffsetConfig.Length)
            return null;

        return _comboList[comboIndex].SelfMoveOffsetConfig[eventIndex];
    }

    public MoveOffsetConfig TryGetTargetMoveOffsetConfig(int comboIndex, int eventIndex)
    {
        if (comboIndex >= _comboList.Length)
            return null;

        if (eventIndex >= _comboList[comboIndex].TargetMoveOffsetConfig.Length)
            return null;

        return _comboList[comboIndex].TargetMoveOffsetConfig[eventIndex];
    }
}
