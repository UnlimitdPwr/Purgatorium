using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialoguePassage
{
    [Header("Passage Information")]
    [SerializeField] private string passageID;
    [SerializeField] private string passageTitle;

    [Header("Dialogue Nodes")]
    [SerializeField]
    private List<DialogueNode> dialogueNodes =
        new List<DialogueNode>();

    public string PassageID => passageID;
    public string PassageTitle => passageTitle;
    public List<DialogueNode> DialogueNodes => dialogueNodes;

    public bool HasDialogue =>
        dialogueNodes != null && dialogueNodes.Count > 0;
}

[CreateAssetMenu(
    fileName = "NewDialogue",
    menuName = "Game/NPC/Dialogue Data"
)]
public class DialogueData : ScriptableObject
{
    [Header("Conversation Information")]
    [SerializeField] private string dialogueID;
    [SerializeField] private string dialogueTitle;

    [Header("Dialogue Sets")]
    [SerializeField]
    private List<DialogueSet> dialogueSets =
        new List<DialogueSet>();

    public string DialogueID => dialogueID;
    public string DialogueTitle => dialogueTitle;
    public List<DialogueSet> DialogueSets => dialogueSets;

    public bool HasDialogue =>
        dialogueSets != null && dialogueSets.Count > 0;
}