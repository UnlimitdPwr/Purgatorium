
using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class NPCProgression : MonoBehaviour
{
    [Header("Progression Flags")]
    [SerializeField]
    private List<string> progressionFlags = new List<string>();

    [Header("Completed Milestones")]
    [SerializeField]
    private List<string> completedMilestones = new List<string>();

    [Header("Interaction Statistics")]
    [SerializeField]
    private int interactionCount;

    public event Action<string> OnProgressionChanged;

    public IReadOnlyList<string> ProgressionFlags => progressionFlags;

    public IReadOnlyList<string> CompletedMilestones => completedMilestones;

    public int InteractionCount => interactionCount;

    // PROGRESSION FLAGS

    public bool HasFlag(string flagID)
    {
        return progressionFlags.Contains(flagID);
    }

    public void SetFlag(string flagID)
    {
        if (string.IsNullOrWhiteSpace(flagID))
            return;

        if (progressionFlags.Contains(flagID))
            return;

        progressionFlags.Add(flagID);

        OnProgressionChanged?.Invoke(flagID);
    }

    public void RemoveFlag(string flagID)
    {
        if (progressionFlags.Remove(flagID))
        {
            OnProgressionChanged?.Invoke(flagID);
        }
    }

    // MILESTONES

    public bool HasCompletedMilestone(string milestoneID)
    {
        return completedMilestones.Contains(milestoneID);
    }

    public void CompleteMilestone(string milestoneID)
    {
        if (string.IsNullOrWhiteSpace(milestoneID))
            return;

        if (completedMilestones.Contains(milestoneID))
            return;

        completedMilestones.Add(milestoneID);

        OnProgressionChanged?.Invoke(milestoneID);
    }

    // INTERACTIONS

    public void RecordInteraction()
    {
        interactionCount++;
    }

    // RESTORE SAVED PROGRESSION

    public void RestoreState(
        List<string> savedFlags,
        List<string> savedMilestones,
        int savedInteractionCount)
    {
        progressionFlags.Clear();
        completedMilestones.Clear();

        if (savedFlags != null)
            progressionFlags.AddRange(savedFlags);

        if (savedMilestones != null)
            completedMilestones.AddRange(savedMilestones);

        interactionCount = Mathf.Max(0, savedInteractionCount);

        OnProgressionChanged?.Invoke("STATE_RESTORED");
    }

    // TEST

    [ContextMenu("Test Progression")]
    private void TestProgression()
    {
        SetFlag("ANCIENT_MAP_FOUND");
        CompleteMilestone("FIRST_MEETING");
        RecordInteraction();

        Debug.Log(
            "Has map: " + HasFlag("ANCIENT_MAP_FOUND"),
            this
        );

        Debug.Log(
            "First meeting completed: " +
            HasCompletedMilestone("FIRST_MEETING"),
            this
        );
    }
}

