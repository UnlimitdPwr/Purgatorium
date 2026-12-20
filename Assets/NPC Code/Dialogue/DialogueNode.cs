
using System;
using UnityEngine;

[Serializable]
public class DialogueNode
{
    [Header("Node Information")]
    [SerializeField] private string nodeID;

    [Header("Dialogue Text")]
    [TextArea(3, 6)]
    [SerializeField] private string dialogueText;

    public string NodeID => nodeID;
    public string DialogueText => dialogueText;
}

