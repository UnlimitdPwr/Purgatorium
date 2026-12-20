using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button continueButton;

    private DialoguePassage currentPassage;
    private NPCDialogue currentNPC;

    private int currentNodeIndex;
    private int dialogueStartedFrame;
    private int inputConsumedFrame = -1;

    private bool isDialogueActive;

    public bool IsDialogueActive => isDialogueActive;

    public bool WasInputConsumedThisFrame =>
        Time.frameCount == inputConsumedFrame;

    private void Awake()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(AdvanceDialogue);
        }
    }

    private void OnDestroy()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(AdvanceDialogue);
        }
    }

    private void Update()
    {
        if (!isDialogueActive) return;

        // Prevent the E press that started dialogue from
        // immediately advancing its first node.
        if (Time.frameCount == dialogueStartedFrame) return;

        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            inputConsumedFrame = Time.frameCount;
            AdvanceDialogue();
        }
    }

    public bool StartDialogue(NPCDialogue npc, DialoguePassage passage)
    {
        if (isDialogueActive) return false;

        if (npc == null || passage == null || !passage.HasDialogue)
        {
            Debug.LogWarning(
                "DialogueManager: Invalid dialogue passage.",
                this
            );

            return false;
        }

        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogError(
                "DialogueManager: Dialogue UI references are missing.",
                this
            );

            return false;
        }

        currentNPC = npc;
        currentPassage = passage;
        currentNodeIndex = 0;

        isDialogueActive = true;
        dialogueStartedFrame = Time.frameCount;

        dialoguePanel.SetActive(true);

        if (speakerNameText != null)
        {
            speakerNameText.text = npc.SpeakerName;
        }

        DisplayCurrentNode();

        return true;
    }

    public void AdvanceDialogue()
    {
        if (!isDialogueActive) return;

        currentNodeIndex++;

        if (currentNodeIndex >= currentPassage.DialogueNodes.Count)
        {
            EndDialogue();
            return;
        }

        DisplayCurrentNode();
    }

    private void DisplayCurrentNode()
    {
        DialogueNode node =
            currentPassage.DialogueNodes[currentNodeIndex];

        dialogueText.text = node.DialogueText;
    }

    public void EndDialogue()
    {
        if (!isDialogueActive) return;

        NPCDialogue previousNPC = currentNPC;

        isDialogueActive = false;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        currentNPC = null;
        currentPassage = null;
        currentNodeIndex = 0;

        if (previousNPC != null)
        {
            previousNPC.OnDialogueEnded();
        }
    }
}
