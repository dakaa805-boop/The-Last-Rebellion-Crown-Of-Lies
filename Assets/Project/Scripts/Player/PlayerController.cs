
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Character Stats")]
    [SerializeField] private CharacterStats characterStats;

    [Header("Character Graphic")]
    [SerializeField] private SpriteRenderer graphic;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool movementEnabled = true;
    private SpriteRenderer spriteRenderer;

    public Vector2 FacingDirection { get; private set; } = Vector2.down;

    public bool MovementEnabled => movementEnabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();

        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
            Debug.LogError("CharacterStats not found on Player!");
        
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!movementEnabled)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (moveInput != Vector2.zero)
        {
            FacingDirection = moveInput;
        }

        // Flip Character Graphic
        if (graphic != null)
        {
            if (moveInput.x < 0)
            {
                graphic.flipX = true;
            }
            else if (moveInput.x > 0)
            {
                graphic.flipX = false;
            }
        }

        if (moveInput.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x < 0)
        {
            spriteRenderer.flipX = false;
        }
    }
    private void FixedUpdate()
    {
        if (!movementEnabled)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float currentSpeed = characterStats != null
            ? characterStats.MovementSpeed
            : 5f;

        rb.linearVelocity = moveInput * currentSpeed;
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!movementEnabled)
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Player Movement: " +
            (movementEnabled ? "Enabled" : "Disabled"));
    }

    public void ResetForNewGame()
    {
        InventorySystem inventory = GetComponent<InventorySystem>();
        EquipmentManager equipment = GetComponent<EquipmentManager>();
        RelicManager relics = GetComponent<RelicManager>();
        PlayerMagic magic = GetComponent<PlayerMagic>();
        PlayerCurrency currency = GetComponent<PlayerCurrency>();
        PlayerHealth health = GetComponent<PlayerHealth>();

        if (inventory != null)
            inventory.RestoreItems(new System.Collections.Generic.List<SavedInventoryStack>());
        if (equipment != null)
            equipment.ResetForNewGame();
        if (relics != null)
            relics.ResetForNewGame();
        if (magic != null)
            magic.ResetForNewGame();
        if (currency != null)
            currency.ResetForNewGame();
        if (health != null)
            health.ResetForNewGame();

        FacingDirection = Vector2.down;
        SetMovementEnabled(true);
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
