
using UnityEngine;

public class Player : Character
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float rotationSpeed = 15f;

    [Header("Jump & Gravity")]
    [SerializeField] private float gravity = -19.62f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 2f;
    [SerializeField] private LayerMask interactableLayer;

    private CharacterController controller;
    public Animator animator;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Equipment")]
    [SerializeField] private Transform itemsocket;
    [SerializeField] private Transform giftSocket;

    [SerializeField] private ToolSO equippedItem;
    [SerializeField] private EquipmentSO equippedGift;

    [SerializeField] private Inventory inventory;

    private GameObject heldToolModel;
    private GameObject heldModel;

    public EquipmentSO EquippedItem => equippedGift;
    public ToolSO EquippedTool => equippedItem;
    public EquipmentSO CurrentItem => equippedGift;

    [SerializeField] private int selectedSlot = -1;

    [Header("Tool System")]
    [SerializeField] private FishingSystem fishingSystem;
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float waterCheckRadius = 2f;

    [Header("Digging System")]
    [SerializeField] private DiggingSystem diggingSystem;
    [SerializeField] private LayerMask diggableLayer;
    [SerializeField] private float digCheckRadius = 2f;

    [SerializeField] private GameObject mapPanel;
    private bool mapOpen;

    [SerializeField] private GameObject questPanal;
    private bool questOpen;

    protected override void Start()
    {
        base.Start();
        mapOpen = false;

        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mapPanel.SetActive(false);


        Debug.Log($"{IdentityName} has entered the game!");
    }

    private void Update()
    {
        Vector3 currentVelocity = velocity;
        currentVelocity.y += gravity * Time.deltaTime;
        velocity = currentVelocity;

        controller.Move(velocity * Time.deltaTime);

        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            currentVelocity = velocity;
            currentVelocity.y = -2f;
            velocity = currentVelocity;
        }

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        Movement(moveDirection);
        Turn(moveDirection);

        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                Jump();
            }
            else
            {
                Debug.Log("Cannot jump: CharacterController is not grounded.");
            }
        }

        HandleInventoryInput();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interaction();
        }
        HandleToolInput();

        if (Input.GetKeyDown(KeyCode.M))
        {
            ForMap();

        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ForQuest();
        }
    }

    public void Movement(Vector3 moveDirection)
    {
        controller.Move(moveDirection * movementSpeed * Time.deltaTime);
        animator.SetFloat("MoveSpeed", moveDirection.magnitude);
    }

    public void Turn(Vector3 moveDirection)
    {
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    public void Jump()
    {
        Vector3 currentVelocity = velocity;
        currentVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity = currentVelocity;
        animator.SetTrigger("Jump");
    }

    private void Interaction()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            transform.position + transform.up * 0.8f,
            transform.forward,
            out hit,
            interactRange,
            interactableLayer))
        {
            Debug.Log("Interacted with: " + hit.collider.name);

            IInteractable interactable =
                hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                interactable.Use(this);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
            transform.position + transform.up * 0.8f,
            transform.forward * interactRange
        );

        Gizmos.color = Color.blue;

        Gizmos.DrawWireSphere(
            transform.position + transform.forward * 1.5f,
            waterCheckRadius
        );
    }

    private GameObject SpawnModel(GameObject modelPrefab, Transform socket)
    {
        if (modelPrefab == null || socket == null)
            return null;

        GameObject model = Instantiate(modelPrefab, socket);

        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = modelPrefab.transform.localRotation;

        return model;
    }

    // =========================
    // Inventory Input
    // =========================

    private void HandleInventoryInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectInventorySlot(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectInventorySlot(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            SelectInventorySlot(2);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            SelectInventorySlot(3);

        if (Input.GetKeyDown(KeyCode.Alpha5))
            SelectInventorySlot(4);
    }

    // =========================
    // Shared Gift & Tool Slot
    // =========================

    public void SelectInventorySlot(int index)
    {
        if (inventory == null) return;

        if (index < 0 || index >= inventory.Gift.Count)
            return;

        // กดช่องเดิมซ้ำ = เอาของลง
        if (selectedSlot == index &&
            (equippedGift != null || equippedItem != null))
        {
            UnequipItem();
            UnequipTool();

            selectedSlot = -1;
            return;
        }

        EquipmentSO gift = inventory.Gift[index];
        ToolSO tool = inventory.Tools[index];

        // ช่องว่าง
        if (gift == null && tool == null)
        {
            Debug.Log("Slot " + (index + 1) + " is empty!");

            UnequipItem();
            UnequipTool();

            selectedSlot = index;
            return;
        }

        // เอาของเดิมออกก่อนเปลี่ยนชิ้นใหม่
        UnequipItem();
        UnequipTool();

        selectedSlot = index;

        // ถ้าเป็น Gift
        if (gift != null)
        {
            equippedGift = gift;

            heldModel = SpawnModel(gift.itemPrefab, giftSocket);

            Debug.Log("Holding Gift: " + gift.itemName);
        }

        // ถ้าเป็น Tool
        else if (tool != null)
        {
            equippedItem = tool;

            heldToolModel = SpawnModel(tool.itemPrefab, itemsocket);

            Debug.Log("Holding Tool: " + tool.itemName);
        }

        Debug.Log("Selected Slot: " + (index + 1));
    }

    // =========================
    // Unequip
    // =========================

    public void UnequipItem()
    {
        if (heldModel != null)
            Destroy(heldModel);

        heldModel = null;
        equippedGift = null;
    }

    public void UnequipTool()
    {
        if (heldToolModel != null)
            Destroy(heldToolModel);

        heldToolModel = null;
        equippedItem = null;
    }

    // =========================
    // Remove Gift
    // =========================

    public void RemoveItem()
    {
        if (equippedGift == null || inventory == null)
            return;

        EquipmentSO itemToRemove = equippedGift;

        bool removed = inventory.RemoveItem(itemToRemove);

        if (removed)
        {
            UnequipItem();
            selectedSlot = -1;

            Debug.Log("Remove!!");
        }
    }

    // =========================
    // Collect Gift
    // =========================

    public bool CollectGift(EquipmentSO equipment)
    {
        if (inventory == null || equipment == null)
            return false;

        return inventory.AddItem(equipment);
    }

    public bool HasGift(EquipmentSO equipment)
    {
        if (inventory == null)
            return false;

        return inventory.HasItem(equipment);
    }

    // =========================
    // Collect Tool
    // =========================

    public bool CollectItem(ToolSO equipment)
    {
        if (inventory == null || equipment == null)
            return false;

        return inventory.AddTool(equipment);
    }

    public bool HasItem(ToolSO equipment)
    {
        if (inventory == null)
            return false;

        return inventory.HasTool(equipment);
    }

    private void HandleToolInput()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (equippedItem == null)
                return;

            // =========================
            // Fishing Rod
            // =========================

            if (equippedItem == null)
                return;

            // =========================
            // Fishing Rod
            // =========================

            if (equippedItem.slot == ToolSlot.FishingRod)
            {
                Collider[] hits = Physics.OverlapSphere(
                    transform.position + transform.forward * 1.5f,
                    waterCheckRadius,
                    waterLayer,
                    QueryTriggerInteraction.Collide
                );

                Debug.Log("Water Found: " + hits.Length);

                if (hits.Length > 0)
                {
                    if (fishingSystem != null)
                        fishingSystem.StartFishing(this);
                }
                else
                {
                    Debug.Log("ต้องอยู่ใกล้น้ำก่อนถึงจะตกปลาได้!");
                }
            }

            // =========================
            // Shovel
            // =========================

            else if (equippedItem.slot == ToolSlot.Shovel)
            {
                Collider[] hits = Physics.OverlapSphere(
                    transform.position + transform.forward * 1.5f,
                    digCheckRadius,
                    diggableLayer,
                    QueryTriggerInteraction.Collide
                );

                Debug.Log("Digging Spot Found: " + hits.Length);

                if (hits.Length > 0)
                {
                    if (diggingSystem != null)
                        diggingSystem.StartDigging(this, hits[0]);
                }
                else
                {
                    Debug.Log("ต้องอยู่ใกล้จุดขุดก่อน!");
                }
            }
        }
    }

    public void ForMap()
    {
        mapOpen = !mapOpen;
        if (mapOpen)
        {
            mapPanel.SetActive(true);
            Debug.Log($"Open");
        }
        else
        {
            mapPanel.SetActive(false);
            Debug.Log("Close");
        }
    }

    public void OpenMap()
    {
        mapPanel.SetActive(true);
        mapOpen = true;
    }

    public void CloseMap()
    {
        mapPanel.SetActive(false);
        mapOpen = false;
    }
    public void ForQuest()
    {
        questOpen = !questOpen;
        if (questOpen)
        {
            questPanal.SetActive(true);
            Debug.Log($"Open");
        }
        else
        {
            questPanal.SetActive(false);
            Debug.Log("Close");
        }

    }
    public void OpenQuest()
    {
        questPanal.SetActive(true);
        questOpen = true;
    }

    public void CloseQuest()
    {
        questPanal.SetActive(false);
        questOpen = false;
    }
}
