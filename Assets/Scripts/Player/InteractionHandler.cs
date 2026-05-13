using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionHandler : MonoBehaviour
{
    public LayerMask interactableLayers;
    public float interactionRange = 3f; 

    [Header("Input References")]
    public InputActionReference RightGripButton; // Only using the right grip button

    private void Start()
    {
        // Bind only the right grip button to the interaction
        RightGripButton.action.performed += AttemptToPickupItems;
    }

    void AttemptToPickupItems(InputAction.CallbackContext context)
    {
        // Output a debug log when the button is pressed
        Debug.Log("InteractionHandler.cs: Attempted To Pickup");

        RaycastHit hit;

        // Raycast to detect interactable objects in the range
        if (Physics.Raycast(transform.position, transform.forward, out hit, interactionRange, interactableLayers))
        {
            Pickup pickup = hit.transform.GetComponent<Pickup>();

            // Pickup item logic
            if (pickup != null)
            {
                GetComponentInParent<WindowHandler>().inventory.AddItem(pickup);
                Debug.Log("InteractionHandler.cs: Picked Up Item!");
            }
        }
    }
}