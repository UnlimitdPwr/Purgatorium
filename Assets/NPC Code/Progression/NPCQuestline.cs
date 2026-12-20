
using System;
using System.Collections.Generic;
using UnityEngine;

public enum NPCQuestState
{
    NotStarted,
    Active,
    Completed,
    Failed
}

public enum NPCQuestObjectiveType
{
    DiscoverLocation,
    DefeatBoss,
    CollectItem,
    SpeakToNPC,
    TriggerWorldEvent,
    Custom
}

[Serializable]
public class NPCQuestObjective
{
    [Header("Objective Information")]
    [SerializeField] private string objectiveID;
    [SerializeField] private string objectiveDescription;

    [Header("Objective Requirements")]
    [SerializeField] private NPCQuestObjectiveType objectiveType;
    [SerializeField] private int requiredAmount = 1;

    [Header("Progress")]
    [SerializeField] private int currentAmount;

    public string ObjectiveID => objectiveID;
    public string ObjectiveDescription => objectiveDescription;
    public NPCQuestObjectiveType ObjectiveType => objectiveType;
    public int RequiredAmount => requiredAmount;
    public int CurrentAmount => currentAmount;

    public bool IsCompleted => currentAmount >= requiredAmount;

    public void AddProgress(int amount)
    {
        if (amount <= 0 || IsCompleted)
            return;

        currentAmount = Mathf.Min(
            currentAmount + amount,
            requiredAmount
        );
    }

    public void Complete()
    {
        currentAmount = requiredAmount;
    }
}

[Serializable]
public class NPCQuestStage
{
    [Header("Stage Information")]
    [SerializeField] private string stageID;
    [SerializeField] private string stageTitle;

    [TextArea(2, 4)]
    [SerializeField] private string stageDescription;

    [Header("Objectives")]
    [SerializeField]
    private List<NPCQuestObjective> objectives =
        new List<NPCQuestObjective>();

    public string StageID => stageID;
    public string StageTitle => stageTitle;
    public string StageDescription => stageDescription;
    public List<NPCQuestObjective> Objectives => objectives;

    public bool AreAllObjectivesCompleted()
    {
        if (objectives == null || objectives.Count == 0)
            return false;

        foreach (NPCQuestObjective objective in objectives)
        {
            if (objective == null || !objective.IsCompleted)
                return false;
        }

        return true;
    }
}

[DisallowMultipleComponent]
public class NPCQuestline : MonoBehaviour
{
    [Header("Questline Information")]
    [SerializeField] private string questID;
    [SerializeField] private string questTitle;

    [Header("Quest Stages")]
    [SerializeField]
    private List<NPCQuestStage> stages =
        new List<NPCQuestStage>();

    [Header("Quest State")]
    [SerializeField]
    private NPCQuestState currentState =
        NPCQuestState.NotStarted;

    [SerializeField] private int currentStageIndex;

    private NPCProgression npcProgression;

    public string QuestID => questID;
    public string QuestTitle => questTitle;
    public NPCQuestState CurrentState => currentState;
    public int CurrentStageIndex => currentStageIndex;

    public NPCQuestStage CurrentStage
    {
        get
        {
            if (currentStageIndex < 0 ||
                currentStageIndex >= stages.Count)
            {
                return null;
            }

            return stages[currentStageIndex];
        }
    }

    private void Awake()
    {
        npcProgression = GetComponent<NPCProgression>();

        if (npcProgression == null)
        {
            Debug.LogError(
                "NPCQuestline: NPCProgression component missing!",
                this
            );
        }
    }

    // ----------------------------------
    // QUEST START
    // ----------------------------------

    public void StartQuest()
    {
        if (currentState != NPCQuestState.NotStarted)
            return;

        if (stages == null || stages.Count == 0)
        {
            Debug.LogWarning(
                "NPCQuestline: No quest stages configured!",
                this
            );

            return;
        }

        currentState = NPCQuestState.Active;
        currentStageIndex = 0;

        Debug.Log(
            $"Quest started: {questTitle}",
            this
        );

        npcProgression?.SetFlag(
            $"QUEST_{questID}_STARTED"
        );
    }

    // ----------------------------------
    // OBJECTIVE PROGRESS
    // ----------------------------------

    public void AddObjectiveProgress(
        string objectiveID,
        int amount = 1
    )
    {
        if (currentState != NPCQuestState.Active)
            return;

        NPCQuestStage stage = CurrentStage;

        if (stage == null)
            return;

        foreach (NPCQuestObjective objective in stage.Objectives)
        {
            if (objective == null ||
                objective.ObjectiveID != objectiveID)
            {
                continue;
            }

            objective.AddProgress(amount);

            Debug.Log(
                $"Objective {objectiveID}: " +
                $"{objective.CurrentAmount}/{objective.RequiredAmount}",
                this
            );

            CheckStageCompletion();
            return;
        }
    }

    public void CompleteObjective(string objectiveID)
    {
        if (currentState != NPCQuestState.Active)
            return;

        NPCQuestStage stage = CurrentStage;

        if (stage == null)
            return;

        foreach (NPCQuestObjective objective in stage.Objectives)
        {
            if (objective == null ||
                objective.ObjectiveID != objectiveID)
            {
                continue;
            }

            objective.Complete();

            Debug.Log(
                $"Objective completed: {objectiveID}",
                this
            );

            CheckStageCompletion();
            return;
        }
    }

    // ----------------------------------
    // STAGE PROGRESSION
    // ----------------------------------

    private void CheckStageCompletion()
    {
        NPCQuestStage stage = CurrentStage;

        if (stage == null || !stage.AreAllObjectivesCompleted())
            return;

        CompleteCurrentStage();
    }

    private void CompleteCurrentStage()
    {
        NPCQuestStage completedStage = CurrentStage;

        Debug.Log(
            $"Quest stage completed: {completedStage.StageTitle}",
            this
        );

        npcProgression?.CompleteMilestone(
            $"QUEST_{questID}_STAGE_{completedStage.StageID}_COMPLETED"
        );

        currentStageIndex++;

        if (currentStageIndex >= stages.Count)
        {
            CompleteQuest();
        }
        else
        {
            Debug.Log(
                $"Next quest stage: {CurrentStage.StageTitle}",
                this
            );
        }
    }

    // ----------------------------------
    // QUEST COMPLETION
    // ----------------------------------

    private void CompleteQuest()
    {
        currentState = NPCQuestState.Completed;

        npcProgression?.SetFlag(
            $"QUEST_{questID}_COMPLETED"
        );

        npcProgression?.CompleteMilestone(
            $"QUEST_{questID}_COMPLETED"
        );

        Debug.Log(
            $"Questline completed: {questTitle}",
            this
        );
    }

    // ----------------------------------
    // QUEST FAILURE
    // ----------------------------------

    public void FailQuest()
    {
        if (currentState != NPCQuestState.Active)
            return;

        currentState = NPCQuestState.Failed;

        npcProgression?.SetFlag(
            $"QUEST_{questID}_FAILED"
        );

        Debug.Log(
            $"Questline failed: {questTitle}",
            this
        );
    }

}
