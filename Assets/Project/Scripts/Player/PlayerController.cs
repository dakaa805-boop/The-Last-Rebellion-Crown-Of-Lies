using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Character Stats")]
    [SerializeField] private CharacterStats characterStats;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    public Vector2 FacingDirection { get; private set; }
        = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
            Debug.LogError("CharacterStats not found on Player!");
    }

    private void Update()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (moveInput != Vector2.zero)
        {
            FacingDirection = moveInput;
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = characterStats != null
            ? characterStats.MovementSpeed
            : 5f;

        rb.linearVelocity = moveInput * currentSpeed;

        if (moveInput != Vector2.zero)
        {
            //Debug.Log("Current Movement Speed: " + currentSpeed);
        }
    }
}