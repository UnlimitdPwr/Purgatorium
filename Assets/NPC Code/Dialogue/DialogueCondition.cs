
using System;
using UnityEngine;

public enum DialogueConditionType
{
    None,
    QuestCompleted,
    RegionDiscovered,
    WorldEventTriggered,
    NPCInteractionCount
}

[Serializable]
public class DialogueCondition
{
    [Header("Condition")]
    [SerializeField] private DialogueConditionType conditionType;

    [SerializeField] private string conditionID;

    [Header("Required Value")]
    [SerializeField] private int requiredValue = 1;

    public DialogueConditionType ConditionType => conditionType;
    public string ConditionID => conditionID;
    public int RequiredValue => requiredValue;
}
