using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class DragDropHandler : MonoBehaviour
{
    public bool isDragging;
    public Slot slotDraggedFrom;
    public Slot slotDraggedTo;
    [Space]
    public Image dragDropIconImage;

    private XRController rightController;  // Reference to the right controller

    private Vector3 controllerTipOffset = new Vector3(0, 0, 0.2f);  // Offset to the tip of the controller (adjust as needed)

    private void Start()
    {
        // Try to find both left and right controllers
        rightController = FindController(XRNode.RightHand);
    }

    // Function to find a specific controller by XRNode
    private XRController FindController(XRNode node)
    {
        var controllers = FindObjectsOfType<XRController>();
        foreach (var controller in controllers)
        {
            if (controller.inputDevice.characteristics.HasFlag(InputDeviceCharacteristics.HeldInHand) &&
                controller.inputDevice.characteristics.HasFlag(node == XRNode.LeftHand ? InputDeviceCharacteristics.Left : InputDeviceCharacteristics.Right))
            {
                return controller;
            }
        }
        return null;  // Return null if no controller is found for the given node
    }

    // The Update method goes here
    private void Update()
    {
        if (isDragging && slotDraggedFrom != null)
        {
            // If you're still dragging, ensure the icon follows the controller.
            dragDropIconImage.sprite = slotDraggedFrom.icon.sprite;
            dragDropIconImage.transform.position = rightController.transform.position + rightController.transform.TransformDirection(controllerTipOffset);
            dragDropIconImage.transform.rotation = rightController.transform.rotation;
        }
        else if (!isDragging && slotDraggedFrom != null)
        {
            // After drop, update the slot so it’s available for interaction again.
            slotDraggedFrom.UpdateSlot();
        }
        else
        {
            dragDropIconImage.transform.position = new Vector3(-10000, 0, 0); // Hide icon when not dragging
        }
    }
}
