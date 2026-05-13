using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    private Player player;
    private AudioSource audioSource;

    [HideInInspector] public Animator anim;
    public Slot slotEquippedOn;
    public GameObject bulletHolePrefab;
    public ItemSO weaponData;
    public bool isAutomatic;
    public ParticleSystem muzzleFlash;
    [Space]
    public Transform shootPoint;
    public LayerMask shootableLayers;
    public LayerMask zombieLayer;

    [Header("Aiming")]
    public float aimSpeed = 10;
    public Vector3 hipPos;
    public Vector3 aimPos;
    public bool isAiming;

    public int damageAmount;

    public Slot equippedSlot; // Reference to the slot script

    [HideInInspector] public bool isReloading;
    [HideInInspector] public bool hasTakenOut;

    private float currentFireRate;
    private float fireRate;

    [Header("Input Reference")]
    public InputActionReference ShootInput;
    public InputActionReference ReloadInput;


    private void Start()
    {
        // Bind only the right grip button to the interaction
        ShootInput.action.performed += Shoot;
        ShootInput.action.performed += Start_Reload;

        player = GetComponentInParent<Player>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        transform.localPosition = hipPos;

        fireRate = weaponData.fireRate;

        currentFireRate = weaponData.fireRate;

        Debug.Log("Weapon: " + weaponData + "is equipped on " + slotEquippedOn + "!");
    }

    private void Update()
        {
            if (slotEquippedOn.data == null)
            UnEquip();

            if (weaponData.itemType == ItemSO.ItemType.Weapon)
            {
                if (currentFireRate < fireRate)
                        currentFireRate += Time.deltaTime;

                // Call the reload function
                //if (Input.GetKeyDown(KeyCode.R) && !player.windowHandler.inventory.opened)
                    //Start_Reload();

                if (player.windowHandler.inventory.opened)
                    return;
            }

            else if (weaponData.itemType == ItemSO.ItemType.MeleeWeapon)
            {
                Debug.Log("Slot.cs: Weapon if statement :Melee Weapon is equipped");

                if (currentFireRate < fireRate)
                    currentFireRate += Time.deltaTime;
            }
    }

    #region Fire Weapon Functions

    public void Shoot(InputAction.CallbackContext context)
    {
        Debug.Log("Weapon.cs: Shoot() was called!");

        if (currentFireRate < fireRate || isReloading || !hasTakenOut || slotEquippedOn.stackSize <= 0 || player.windowHandler.inventory.opened)
            return;

        RaycastHit hit;

        Vector3 shootDir = shootPoint.forward;

        if (Physics.Raycast(shootPoint.position, shootDir, out hit, weaponData.range, shootableLayers))
        {
            GameObject bulletHole = Instantiate(bulletHolePrefab, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
        }

        if(muzzleFlash != null)
        {
            muzzleFlash.Stop();
            muzzleFlash.startRotation = Random.Range(0, 360);
            muzzleFlash.Play();
        }

        else
        {
            Debug.LogWarning("Muzzle is not assigned");
        }

        audioSource.PlayOneShot(weaponData.shootSound);

        currentFireRate = 0;

        //Remove ammo
        slotEquippedOn.stackSize--;
        slotEquippedOn.UpdateSlot();
    }
    public void Start_Reload(InputAction.CallbackContext context)
    {
        Debug.Log("Weapon.cs: Start_Reload() was called!");

        if (isReloading || slotEquippedOn.stackSize >= weaponData.magSize || !hasTakenOut || !CheckForBullets(weaponData.bulletData, weaponData.magSize))
            return;

        audioSource.PlayOneShot(weaponData.reloadSound);

        isReloading = true;
    }
    public void Finish_Reload()
    {
        isReloading = false;

        TakeBullets(weaponData.bulletData, weaponData.magSize);
    }
    private bool CheckForBullets(ItemSO bulletData, int magSize)
    {
        InventoryManager inventory = GetComponentInParent<Player>().GetComponentInChildren<InventoryManager>();

        int amountfound = 0;

        for (int b = 0; b < inventory.inventorySlots.Length; b++)
        {
            if (!inventory.inventorySlots[b].IsEmpty)
            {
                if (inventory.inventorySlots[b].data == bulletData)
                {
                    amountfound += inventory.inventorySlots[b].stackSize;
                }
            }
        }


        if (amountfound < 1)
            return false;

        return true;
    }
    public void TakeBullets(ItemSO bulletData, int magSize)
    {
        InventoryManager inventory = GetComponentInParent<Player>().GetComponentInChildren<InventoryManager>();

        int ammoToReload = weaponData.magSize - slotEquippedOn.stackSize;
        int ammoInTheInventory = 0;

        // CHECK FOR THE BULLETS
        for (int i = 0; i < inventory.inventorySlots.Length; i++)
        {
            if (!inventory.inventorySlots[i].IsEmpty)
            {
                if (inventory.inventorySlots[i].data == bulletData)
                {
                    ammoInTheInventory += inventory.inventorySlots[i].stackSize;
                }
            }
        }


        int ammoToTakeFromInventory = (ammoInTheInventory >= ammoToReload) ? ammoToReload : ammoInTheInventory;


        // TAKE THE BULLETS FROM THE INVENTORY
        for (int i = 0; i < inventory.inventorySlots.Length; i++)
        {
            if (!inventory.inventorySlots[i].IsEmpty && ammoToTakeFromInventory > 0)
            {
                if (inventory.inventorySlots[i].data == bulletData)
                {
                    if (inventory.inventorySlots[i].stackSize <= ammoToTakeFromInventory)
                    {
                        slotEquippedOn.stackSize += inventory.inventorySlots[i].stackSize;
                        ammoToTakeFromInventory -= inventory.inventorySlots[i].stackSize;
                        inventory.inventorySlots[i].Clean();
                    }
                    else if (inventory.inventorySlots[i].stackSize > ammoToTakeFromInventory)
                    {
                        slotEquippedOn.stackSize = weaponData.magSize;
                        inventory.inventorySlots[i].stackSize -= ammoToTakeFromInventory;
                        ammoToTakeFromInventory = 0;
                        inventory.inventorySlots[i].UpdateSlot();
                    }
                }
            }
        }


        slotEquippedOn.UpdateSlot();

    }

    #endregion

    //Melee Function
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit Something");

        if (collision.gameObject.CompareTag("Zombie"))
        {
            Debug.Log("Hit Zombie");

            EnemyAI zombie = collision.gameObject.GetComponent<EnemyAI>();

            if (zombie != null)
            {
                zombie.enemyHealth -= weaponData.damage;
            }
        }
    }

    //EQUIP WEAPON
    public void Equip(Slot slot)
    {
        equippedSlot = slot;

        gameObject.SetActive(true);

        slotEquippedOn = slot;  // Ensure slotEquippedOn is assigned here
        slotEquippedOn.weaponEquipped = this;

        Debug.Log("Weapon.cs: Equip() has been called");

        transform.localPosition = hipPos;
    }

    //UNEQUIP WEAPON
    public void UnEquip()
    {

        if (slotEquippedOn != null)
        {
            slotEquippedOn.weaponEquipped = null;
            slotEquippedOn = null;
        }
        else
        {
            Debug.LogError("slotEquippedOn is null, cannot unequip weapon.");
        }

        isReloading = false;
        hasTakenOut = false;
        Debug.Log("Weapon.cs: UnEquip has been called");

        gameObject.SetActive(false);
    }
}