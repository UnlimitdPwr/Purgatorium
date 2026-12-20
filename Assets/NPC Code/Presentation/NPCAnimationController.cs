
using UnityEngine;

[DisallowMultipleComponent]
public class NPCAnimationController : MonoBehaviour
{
    [Header("Animation References")]
    [SerializeField] private Animator animator;

    [Header("Animation Settings")]
    [SerializeField] private string idleTrigger = "Idle";
    [SerializeField] private string talkingTrigger = "Talking";
    [SerializeField] private string surprisedTrigger = "Surprised";
    [SerializeField] private string sadTrigger = "Sad";

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogWarning(
                "NPCAnimationController: No Animator found!",
                this
            );
        }
    }

    public void PlayIdle()
    {
        PlayAnimation(idleTrigger);
    }

    public void PlayTalking()
    {
        PlayAnimation(talkingTrigger);
    }

    public void PlaySurprised()
    {
        PlayAnimation(surprisedTrigger);
    }

    public void PlaySad()
    {
        PlayAnimation(sadTrigger);
    }

    public void PlayAnimation(string triggerName)
    {
        if (animator == null || string.IsNullOrEmpty(triggerName))
            return;

        animator.SetTrigger(triggerName);
    }

    public void ResetAnimationTriggers()
    {
        if (animator == null)
            return;

        animator.ResetTrigger(idleTrigger);
        animator.ResetTrigger(talkingTrigger);
        animator.ResetTrigger(surprisedTrigger);
        animator.ResetTrigger(sadTrigger);
    }
}

