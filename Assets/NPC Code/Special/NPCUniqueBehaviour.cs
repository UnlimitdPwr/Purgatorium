
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class NPCUniqueAction
{
    [Header("Action")]
    [SerializeField] private string actionID;

    [Header("Execution")]
    [SerializeField] private UnityEvent onActionExecuted;

    public string ActionID => actionID;

    public void Execute()
    {
        onActionExecuted?.Invoke();
    }
}

[DisallowMultipleComponent]
public class NPCUniqueBehaviour : MonoBehaviour
{
    [Header("Unique NPC Actions")]
    [SerializeField]
    private List<NPCUniqueAction> uniqueActions =
        new List<NPCUniqueAction>();

    public void ExecuteAction(string actionID)
    {
        if (string.IsNullOrWhiteSpace(actionID))
            return;

        foreach (NPCUniqueAction action in uniqueActions)
        {
            if (action == null)
                continue;

            if (action.ActionID != actionID)
                continue;

            action.Execute();

            Debug.Log(
                $"{gameObject.name} executed unique action: {actionID}",
                this
            );

            return;
        }

        Debug.LogWarning(
            $"NPCUniqueBehaviour: Action '{actionID}' not found!",
            this
        );
    }

    [ContextMenu("Test: Execute First Unique Action")]
    private void TestFirstAction()
    {
        if (uniqueActions.Count == 0)
        {
            Debug.LogWarning("No unique actions configured.", this);
            return;
        }

        ExecuteAction(uniqueActions[0].ActionID);
    }
}
