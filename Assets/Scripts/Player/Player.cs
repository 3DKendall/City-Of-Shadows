using UnityEngine;

public class Player : MonoBehaviour
{
    [HideInInspector] public WindowHandler windowHandler;
    [HideInInspector] public CameraLook cam;

    private void Start()
    {
        windowHandler = GetComponent<WindowHandler>();
    }

    private void Update()
    {
        if (GetComponent<PlayerStats>().health <= 0)
        {
            if (!GetComponent<PlayerStats>().isDead)
                Die();

                return;
        }
    }

    private void Die()
    {
        windowHandler.inventory.opened = false;

        //DROP INVENTORY
        for (int i = 0; i < windowHandler.inventory.inventorySlots.Length; i++)
        {
            windowHandler.inventory.inventorySlots[i].Drop();
        }

        windowHandler.deathScreen.gameObject.SetActive(true);

        GetComponent<PlayerStats>().isDead = true;
    }

}
