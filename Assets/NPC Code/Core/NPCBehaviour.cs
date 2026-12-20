
using UnityEngine;

public enum NPCState
{
    Idle,
    Talking,
    Observing,
    Sleeping,
    Special
}

[DisallowMultipleComponent]
public class NPCBehaviour : MonoBehaviour
{
    [Header("Behaviour")]
    [SerializeField] private NPCState startingState = NPCState.Idle;

    private NPCState currentState;

    public NPCState CurrentState => currentState;

    private void Start()
    {
        SetState(startingState);
    }

    public void SetState(NPCState newState)
    {
        if (currentState == newState)
        {
            return;
        }

        currentState = newState;

        Debug.Log(
            $"{gameObject.name} changed state to {currentState}.",
            this
        );
    }
}

