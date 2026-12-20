
using UnityEngine;

[DisallowMultipleComponent]
public class NPCLocation : MonoBehaviour
{
    [Header("Current Location")]
    [SerializeField]
    private string currentLocationID;

    private NPCController npcController;

    public string CurrentLocationID => currentLocationID;

    private void Awake()
    {
        npcController = GetComponent<NPCController>();

        // Initialize location from NPC identity.
        if (npcController != null &&
            npcController.Identity != null)
        {
            if (string.IsNullOrWhiteSpace(currentLocationID))
            {
                currentLocationID =
                    npcController.Identity.DefaultLocationID;
            }
        }
    }

    public void SetLocation(string newLocationID)
    {
        currentLocationID = newLocationID;

        Debug.Log(
            $"{gameObject.name} current location: {currentLocationID}",
            this
        );
    }
}
