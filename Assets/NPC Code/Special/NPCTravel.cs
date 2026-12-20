
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class NPCTravelDestination
{
    [Header("Destination")]
    [SerializeField] private string locationID;
    [SerializeField] private Transform spawnPoint;

    [Header("Arrival Event")]
    [SerializeField] private UnityEvent onArrival;

    public string LocationID => locationID;
    public Transform SpawnPoint => spawnPoint;

    public void TriggerArrival()
    {
        onArrival?.Invoke();
    }
}

[DisallowMultipleComponent]
public class NPCTravel : MonoBehaviour
{
    [Header("Travel Destinations")]
    [SerializeField]
    private List<NPCTravelDestination> destinations =
        new List<NPCTravelDestination>();

    private NPCLocation npcLocation;

    private void Awake()
    {
        npcLocation = GetComponent<NPCLocation>();

        if (npcLocation == null)
        {
            Debug.LogError(
                "NPCTravel: NPCLocation component is missing!",
                this
            );
        }
    }

    public bool TravelTo(string destinationLocationID)
    {
        if (npcLocation == null)
            return false;

        if (string.IsNullOrWhiteSpace(destinationLocationID))
            return false;

        foreach (NPCTravelDestination destination in destinations)
        {
            if (destination == null)
                continue;

            if (destination.LocationID != destinationLocationID)
                continue;

            if (destination.SpawnPoint == null)
            {
                Debug.LogError(
                    "NPCTravel: Destination has no spawn point!",
                    this
                );

                return false;
            }

            transform.position = destination.SpawnPoint.position;

            npcLocation.SetLocation(destinationLocationID);

            destination.TriggerArrival();

            Debug.Log(
                $"{gameObject.name} travelled to {destinationLocationID}.",
                this
            );

            return true;
        }

        Debug.LogWarning(
            $"NPCTravel: Destination {destinationLocationID} was not found!",
            this
        );

        return false;
    }


    [ContextMenu("Test: Travel to Ancient Ruins")]
    private void TestTravelToRuins()
    {
        TravelTo("LOC_ANCIENT_RUINS");
    }

    [ContextMenu("Test: Return to Forgotten Village")]
    private void TestTravelToVillage()
    {
        TravelTo("LOC_FORGOTTEN_VILLAGE");
    }

}
