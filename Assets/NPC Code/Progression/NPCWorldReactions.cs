
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class NPCWorldReaction
{
    [Header("World Event")]
    [SerializeField] private string eventID;

    [Header("Reaction Configuration")]
    [SerializeField] private string progressionFlagID;
    [SerializeField] private bool triggerOnlyOnce = true;

    [Header("Reaction Event")]
    [SerializeField] private UnityEvent onReaction;

    private bool hasReacted;

    public string EventID => eventID;

    public bool TryReact(string receivedEventID, NPCProgression progression)
    {
        if (string.IsNullOrWhiteSpace(eventID))
            return false;

        if (eventID != receivedEventID)
            return false;

        if (triggerOnlyOnce && hasReacted)
            return false;

        hasReacted = true;

        if (!string.IsNullOrWhiteSpace(progressionFlagID))
        {
            progression?.SetFlag(progressionFlagID);
        }

        onReaction?.Invoke();

        return true;
    }
}

[DisallowMultipleComponent]
public class NPCWorldReactions : MonoBehaviour
{
    [Header("World Reactions")]
    [SerializeField]
    private List<NPCWorldReaction> reactions =
        new List<NPCWorldReaction>();

    private NPCProgression npcProgression;

    private void Awake()
    {
        npcProgression = GetComponent<NPCProgression>();

        if (npcProgression == null)
        {
            Debug.LogWarning(
                "NPCWorldReactions: NPCProgression component missing.",
                this
            );
        }
    }

    public void ReactToWorldEvent(string eventID)
    {
        if (string.IsNullOrWhiteSpace(eventID))
            return;

        foreach (NPCWorldReaction reaction in reactions)
        {
            if (reaction == null)
                continue;

            if (reaction.TryReact(eventID, npcProgression))
            {
                Debug.Log(
                    $"{gameObject.name} reacted to world event: {eventID}",
                    this
                );
            }
        }
    }

}
