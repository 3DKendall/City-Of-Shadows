using UnityEngine;

public class WindowHandler : MonoBehaviour
{
    public bool windowOpened;

    [Header("UI References")]
    public InventoryManager inventory;
    public PlayerStats playerStats;
    public DeathScreen deathScreen;


    private void Start()
    {
        inventory = GetComponentInChildren<InventoryManager>();
        playerStats = GetComponent<PlayerStats>();
    }
}