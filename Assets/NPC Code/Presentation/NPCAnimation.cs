
using UnityEngine;

[DisallowMultipleComponent]
public class NPCAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private NPCBehaviour npcBehaviour;

    private void Awake()
    {
        npcBehaviour = GetComponent<NPCBehaviour>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (npcBehaviour == null)
        {
            Debug.LogError(
                "NPCAnimation: No NPCBehaviour found!",
                this
            );
        }

        if (animator == null)
        {
            Debug.LogError(
                "NPCAnimation: No Animator found!",
                this
            );
        }
    }

    private void Update()
    {
        if (npcBehaviour == null || animator == null)
        {
            return;
        }

        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        animator.SetInteger(
            "NPCState",
            (int)npcBehaviour.CurrentState
        );
    }
}
