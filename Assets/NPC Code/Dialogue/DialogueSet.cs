using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueSet
{
    [Header("Set Information")]
    [SerializeField] private string setID;
    [SerializeField] private string setTitle;

    [Header("Location")]
    [SerializeField] private string locationID;

    [Header("Selection Priority")]
    [SerializeField] private int priority;

    [Header("Dialogue Passages")]
    [SerializeField]
    private List<DialoguePassage> passages =
        new List<DialoguePassage>();

    public string SetID => setID;
    public string SetTitle => setTitle;
    public string LocationID => locationID;
    public int Priority => priority;
    public List<DialoguePassage> Passages => passages;

    public bool HasDialogue =>
        passages != null && passages.Count > 0;

    public bool MatchesLocation(string currentLocationID)
    {
        // An empty location ID means this is a global dialogue set.
        if (string.IsNullOrWhiteSpace(locationID))
            return true;

        return locationID == currentLocationID;
    }
}