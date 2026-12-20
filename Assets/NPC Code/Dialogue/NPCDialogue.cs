using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class NPCDialogue : MonoBehaviour
{
    [Header("NPC Information")]
    [SerializeField] private NPCIdentity identity;

    [Header("Dialogue Configuration")]
    [SerializeField] private DialogueData dialogueData;

    [Header("Dialogue Manager")]
    [SerializeField] private DialogueManager dialogueManager;

    private NPCInteraction npcInteraction;
    private NPCLocation npcLocation;

    // Stores independent passage progress for each DialogueSet.
    private Dictionary<string, int> passageProgress =
        new Dictionary<string, int>();

    private DialogueSet currentDialogueSet;

    public string SpeakerName =>
        identity != null ? identity.DisplayName : gameObject.name;

    private void Awake()
    {
        npcInteraction = GetComponentInChildren<NPCInteraction>();
        npcLocation = GetComponent<NPCLocation>();

        if (identity == null)
        {
            NPCController controller = GetComponent<NPCController>();

            if (controller != null)
            {
                identity = controller.Identity;
            }
        }

        if (dialogueManager == null)
        {
            dialogueManager =
                FindFirstObjectByType<DialogueManager>();
        }
    }

    public void StartNPCDialogue()
    {
        if (dialogueData == null || !dialogueData.HasDialogue)
        {
            Debug.LogWarning(
                "NPCDialogue: No dialogue data assigned!",
                this
            );

            ReleaseInteraction();
            return;
        }

        if (dialogueManager == null || npcLocation == null)
        {
            Debug.LogError(
                "NPCDialogue: DialogueManager or NPCLocation missing!",
                this
            );

            ReleaseInteraction();
            return;
        }

        currentDialogueSet = FindBestDialogueSet();

        if (currentDialogueSet == null)
        {
            Debug.LogWarning(
                $"NPCDialogue: No dialogue set available at " +
                $"{npcLocation.CurrentLocationID}.",
                this
            );

            ReleaseInteraction();
            return;
        }

        int passageIndex = GetPassageIndex(currentDialogueSet);

        // Skip empty passages.
        while (
            passageIndex < currentDialogueSet.Passages.Count &&
            !currentDialogueSet.Passages[passageIndex].HasDialogue
        )
        {
            passageIndex++;
        }

        if (passageIndex >= currentDialogueSet.Passages.Count)
        {
            Debug.LogWarning(
                $"NPCDialogue: No playable passages in " +
                $"{currentDialogueSet.SetTitle}.",
                this
            );

            ReleaseInteraction();
            return;
        }

        // Save the corrected index if empty passages were skipped.
        passageProgress[currentDialogueSet.SetID] = passageIndex;

        DialoguePassage passage =
            currentDialogueSet.Passages[passageIndex];

        Debug.Log(
            $"Starting {currentDialogueSet.SetTitle}, " +
            $"passage {passageIndex + 1}.",
            this
        );

        if (!dialogueManager.StartDialogue(this, passage))
        {
            ReleaseInteraction();
        }
    }

    private DialogueSet FindBestDialogueSet()
    {
        DialogueSet bestSet = null;

        string currentLocationID =
            npcLocation.CurrentLocationID;

        foreach (DialogueSet set in dialogueData.DialogueSets)
        {
            if (set == null || !set.HasDialogue)
                continue;

            if (!set.MatchesLocation(currentLocationID))
                continue;

            if (bestSet == null || set.Priority > bestSet.Priority)
            {
                bestSet = set;
            }
        }

        return bestSet;
    }

    private int GetPassageIndex(DialogueSet set)
    {
        if (passageProgress.TryGetValue(set.SetID, out int index))
        {
            return index;
        }

        return 0;
    }

    public void OnDialogueEnded()
    {
        if (currentDialogueSet != null)
        {
            int currentIndex =
                GetPassageIndex(currentDialogueSet);

            int finalIndex =
                currentDialogueSet.Passages.Count - 1;

            // Advance if another passage exists.
            // Otherwise, keep the final passage selected.
            if (currentIndex < finalIndex)
            {
                currentIndex++;
            }

            passageProgress[currentDialogueSet.SetID] =
                currentIndex;
        }

        currentDialogueSet = null;

        ReleaseInteraction();
    }

    private void ReleaseInteraction()
    {
        if (npcInteraction != null)
        {
            npcInteraction.EndInteraction();
        }
    }
}
