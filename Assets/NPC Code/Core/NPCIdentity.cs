
using UnityEngine;

public enum NPCArchetype
{
    Standard,
    Merchant,
    Companion,
    Traveller,
    Special
}

[CreateAssetMenu(
    fileName = "NewNPC",
    menuName = "Game/NPC/NPC Identity"
)]
public class NPCIdentity : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string npcID;
    [SerializeField] private string displayName;

    [TextArea(3, 6)]
    [SerializeField] private string description;

    [SerializeField] private NPCArchetype archetype;
    [SerializeField] private bool isUnique = true;

    [Header("Visuals")]
    [SerializeField] private Sprite dialoguePortrait;
    [SerializeField] private GameObject characterPrefab;

    [Header("World Placement")]
    [SerializeField] private string defaultRegionID;
    [SerializeField] private string defaultLocationID;

    // Public read-only access

    public string NPCID => npcID;
    public string DisplayName => displayName;
    public string Description => description;

    public NPCArchetype Archetype => archetype;
    public bool IsUnique => isUnique;

    public Sprite DialoguePortrait => dialoguePortrait;
    public GameObject CharacterPrefab => characterPrefab;

    public string DefaultRegionID => defaultRegionID;
    public string DefaultLocationID => defaultLocationID;
}
