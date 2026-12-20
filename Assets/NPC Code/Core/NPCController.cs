
using UnityEngine;

[DisallowMultipleComponent]
public class NPCController : MonoBehaviour
{
    [Header("NPC Configuration")]
    [SerializeField] private NPCIdentity identity;

    [Header("Initialization")]
    [SerializeField] private bool initializeOnAwake = true;

    // Runtime state
    private bool isInitialized;

    // Public access
    public NPCIdentity Identity => identity;
    public bool IsInitialized => isInitialized;

    private void Awake()
    {
        if (initializeOnAwake)
        {
            Initialize();
        }
    }

    /// <summary>
    /// Initializes this NPC using its assigned identity.
    /// </summary>
    public bool Initialize()
    {
        // Prevent accidental repeated initialization.
        if (isInitialized)
        {
            return true;
        }

        // Check whether an identity has been assigned.
        if (identity == null)
        {
            Debug.LogError(
                "NPCController: No NPCIdentity assigned!",
                this
            );

            return false;
        }

        // Validate the NPC's unique identifier.
        if (string.IsNullOrWhiteSpace(identity.NPCID))
        {
            Debug.LogError(
                "NPCController: NPC has no valid ID!",
                this
            );

            return false;
        }

        // Initialization successful.
        isInitialized = true;

        Debug.Log(
            $"NPC Initialized: {identity.DisplayName} ({identity.NPCID})",
            this
        );

        return true;
    }

    /// <summary>
    /// Returns the NPC's unique identifier.
    /// </summary>
    public string GetNPCID()
    {
        if (identity == null)
        {
            return null;
        }

        return identity.NPCID;
    }

    private void OnValidate()
    {
        if (identity == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(identity.NPCID))
        {
            Debug.LogWarning(
                "NPCController: Assigned NPCIdentity has no NPC ID.",
                this
            );
        }
    }
}
