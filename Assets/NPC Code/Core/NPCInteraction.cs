using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class NPCInteraction : MonoBehaviour, IInteractable
{
    [Header("Interaction")]
    [SerializeField] private UnityEvent onInteractionStarted;

    private NPCBehaviour npcBehaviour;
    private bool isInteracting;

    public bool IsInteracting => isInteracting;

    private void Awake()
    {
        npcBehaviour = GetComponentInParent<NPCBehaviour>();

        if (npcBehaviour == null)
        {
            Debug.LogError(
                "NPCInteraction: No NPCBehaviour found!",
                this
            );
        }
    }

    public void Interact(GameObject interactor)
    {
        if (isInteracting) return;
        if (npcBehaviour == null) return;

        isInteracting = true;

        npcBehaviour.SetState(NPCState.Talking);

        onInteractionStarted?.Invoke();
    }

    public void EndInteraction()
    {
        if (!isInteracting) return;

        isInteracting = false;

        if (npcBehaviour != null)
        {
            npcBehaviour.SetState(NPCState.Idle);
        }
    }
}
