using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Processors;
using TMPro;

public class Slot : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    private DragDropHandler dragDropHandler;
    private InventoryManager inventory;
    public Weapon weaponEquipped;


    public ItemSO data;
    public int stackSize;
    [Space]
    public Image icon;
    public TMP_Text stackText;

    private bool isEmpty;
    public bool IsEmpty => isEmpty;

    private void Start()
    {
        dragDropHandler = GetComponentInParent<Player>().GetComponentInChildren<DragDropHandler>();
        inventory = GetComponentInParent<Player>().GetComponentInChildren<InventoryManager>();

        UpdateSlot();
    }

    public void UpdateSlot()
    {
        // If the slot is empty after dropping, make sure it reflects that change.
        if (data == null)
        {
            isEmpty = true;
            icon.gameObject.SetActive(false);
            stackText.gameObject.SetActive(false);
        }
        else
        {
            isEmpty = false;
            icon.sprite = data.icon;
            stackText.text = $"x{stackSize}";
            icon.gameObject.SetActive(true);
            stackText.gameObject.SetActive(true);
        }
    }


    public void AddItemToSlot(ItemSO data_, int stackSize_)
    {
        data = data_;
        stackSize = stackSize_;
    }

    public void AddStackAmount(int stackSize_)
    {
        stackSize += stackSize_;
    }



    public void Drop()
    {
        dragDropHandler.isDragging = false;
        dragDropHandler.slotDraggedFrom = null;
        dragDropHandler.slotDraggedTo = null;

        // UNEQUIP the weapon before dropping it
        if (weaponEquipped != null)
        {
            weaponEquipped.UnEquip(); // <---- Ensures unequip happens
            weaponEquipped = null;
        }

        Debug.Log($"{name} was unequipped!");

        GetComponentInParent<Player>().GetComponentInChildren<InventoryManager>().DropItem(this);
        UpdateSlot();
    }


    public void Clean()
    {
        data = null;
        stackSize = 0;

        UpdateSlot();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!dragDropHandler.isDragging && !isEmpty)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                dragDropHandler.slotDraggedFrom = this;
                dragDropHandler.isDragging = true;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (dragDropHandler.isDragging)
        {
            if (dragDropHandler.slotDraggedTo == null)
            {
                // Make sure you reset the state of the item after dropping.
                Drop();
                dragDropHandler.isDragging = false;
            }
            else if (dragDropHandler.slotDraggedTo != null)
            {
                // Drop and move item to new slot
                inventory.DragDrop(dragDropHandler.slotDraggedFrom, dragDropHandler.slotDraggedTo);
                dragDropHandler.isDragging = false;
            }
        }
    }


    public void Try_Use()
    {
        Debug.Log("Try_Use() was called");

        if (data == null)
            return;

        if (data.itemType == ItemSO.ItemType.Weapon || data.itemType == ItemSO.ItemType.MeleeWeapon)
        {
            bool shouldJustUnequip = false;

            //UNQUEIP ALL ACTIVE WEAPONS
            for (int i = 0; i < inventory.weapons.Length; i++)
            {
                if (inventory.weapons[i].gameObject.activeSelf)
                {
                    if (inventory.weapons[i].slotEquippedOn == this)
                        shouldJustUnequip = true;

                    inventory.weapons[i].UnEquip();
                }
            }

            if (shouldJustUnequip)
                return;

            //EQUIP WEAPONS
            for (int i = 0; i < inventory.weapons.Length; i++)
            {
                if (inventory.weapons[i].weaponData == data)
                {
                    inventory.weapons[i].Equip(this);
                }
            }

        }

        if (data.itemType == ItemSO.ItemType.Consumable)
        {
            if(stackSize > 0)
            {
                Debug.Log("Tryed to consume");
                Consume();
            }

            else
            {
                Debug.LogWarning("Cannot use it");
            }

        }
    }

    public void Consume()
    {
        PlayerStats stats = GetComponentInParent<PlayerStats>();

        // Check if there is a valid item and the stack size is greater than 0 before consumption
        if (stackSize > 0)
        {
            stats.health += data.healthChange;
            stats.hunger += data.hungerChange;
            stats.thirst += data.thirstChange;

            stackSize--;  // Decrease the stack size

            // If stack size reaches 0, clean up the slot
            if (stackSize <= 0)
            {
                Clean();  // Clean up the slot if the stack is empty
            }

            UpdateSlot();  // Update the UI after consumption
        }
        else
        {
            Debug.LogWarning("Cannot consume item. Stack size is 0 or less.");
        }
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (dragDropHandler.isDragging)
        {
            dragDropHandler.slotDraggedTo = this;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dragDropHandler.slotDraggedTo = null;
    }
}

