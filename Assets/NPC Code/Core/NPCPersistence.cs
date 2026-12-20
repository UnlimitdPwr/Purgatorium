
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NPCSaveData
{
    public string npcID;
    public string locationID;

    public List<string> progressionFlags = new List<string>();
    public List<string> completedMilestones = new List<string>();

    public int interactionCount;
}

[DisallowMultipleComponent]
public class NPCPersistence : MonoBehaviour
{
    private NPCController npcController;
    private NPCLocation npcLocation;
    private NPCProgression npcProgression;
    private NPCTravel npcTravel;

    private void Awake()
    {
        npcController = GetComponent<NPCController>();
        npcLocation = GetComponent<NPCLocation>();
        npcProgression = GetComponent<NPCProgression>();
        npcTravel = GetComponent<NPCTravel>();

        if (npcController == null ||
            npcLocation == null ||
            npcProgression == null)
        {
            Debug.LogError(
                "NPCPersistence: Required NPC components are missing!",
                this
            );
        }
    }

    // CAPTURE NPC DATA

    public NPCSaveData CaptureSaveData()
    {
        if (!HasRequiredComponents())
            return null;

        return new NPCSaveData
        {
            npcID = npcController.GetNPCID(),

            locationID = npcLocation.CurrentLocationID,

            progressionFlags =
                new List<string>(
                    npcProgression.ProgressionFlags
                ),

            completedMilestones =
                new List<string>(
                    npcProgression.CompletedMilestones
                ),

            interactionCount =
                npcProgression.InteractionCount
        };
    }

    // CONVERT DATA TO JSON

    public string SaveToJson()
    {
        NPCSaveData saveData = CaptureSaveData();

        if (saveData == null)
            return null;

        return JsonUtility.ToJson(saveData, true);
    }

    // RESTORE NPC DATA FROM JSON

    public bool LoadFromJson(string json)
    {
        if (!HasRequiredComponents())
            return false;

        if (string.IsNullOrWhiteSpace(json))
            return false;

        NPCSaveData saveData;

        try
        {
            saveData = JsonUtility.FromJson<NPCSaveData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "NPCPersistence: Could not read save data. " +
                exception.Message,
                this
            );

            return false;
        }

        if (saveData == null)
            return false;

        // Verify NPC identity.

        if (saveData.npcID != npcController.GetNPCID())
        {
            Debug.LogError(
                "NPCPersistence: Save data belongs to another NPC!",
                this
            );

            return false;
        }

        // Restore location.

        bool locationRestored = false;

        if (npcTravel != null &&
            !string.IsNullOrWhiteSpace(saveData.locationID))
        {
            locationRestored =
                npcTravel.TravelTo(saveData.locationID);
        }

        // If no travel destination is configured,
        // restore the location ID directly.

        if (!locationRestored)
        {
            npcLocation.SetLocation(saveData.locationID);
        }

        // Restore progression.

        npcProgression.RestoreState(
            saveData.progressionFlags,
            saveData.completedMilestones,
            saveData.interactionCount
        );

        Debug.Log(
            $"NPCPersistence: Restored {saveData.npcID}.",
            this
        );

        return true;
    }

    // VALIDATION

    private bool HasRequiredComponents()
    {
        return npcController != null &&
               npcLocation != null &&
               npcProgression != null;
    }

    // TEST: PRINT SAVE DATA

    [ContextMenu("Test: Print Save Data")]
    private void TestSave()
    {
        string json = SaveToJson();

        if (!string.IsNullOrEmpty(json))
        {
            Debug.Log(
                "NPC SAVE DATA:\n" + json,
                this
            );
        }
    }
}
