using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Jump")]
    public float jumpForce = 12f;

    [Header("Roll")]
    public float rollDuration = 0.6f;
    public Vector2 rollSize = new Vector2(0.3f, 0.2f);
    public Vector2 rollOffset = new Vector2(0f, -0.16f);

    [Header("Input")]
    public float holdThreshold = 0.25f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private Animator anim;

    private Vector2 normalSize;
    private Vector2 normalOffset;

    private bool isGrounded;
    private bool isRolling;

    private float holdTimer;
    private bool isHolding;

    [Header("Audio")]
    public AudioClip jumpSound;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        normalSize = box.size;
        normalOffset = box.offset;
    }

    void Update()
    {
        CheckGround();
        HandleInput();
    }


    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }


    void HandleInput()
    {
        //press
        if (Input.GetMouseButtonDown(0))
        {
            holdTimer = 0f;
            isHolding = true;
        }

        //hold
        if (Input.GetMouseButton(0) && isHolding)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdThreshold)
            {
                isHolding = false;
                StartRoll();
            }
        }

        //released quickly > jump
        if (Input.GetMouseButtonUp(0) && isHolding)
        {
            Jump();
            isHolding = false;
        }
    }


    void Jump()
    {
        if (!isGrounded || isRolling) return;

        if (jumpSound != null)
        {
            AudioSource.PlayClipAtPoint(jumpSound, transform.position, 3f);
        }

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }


    void StartRoll()
    {
        if (!isRolling)
            StartCoroutine(Roll());
    }

    IEnumerator Roll()
    {
        isRolling = true;

        // Animation
        if (anim != null)
            anim.SetTrigger("roll");

        // Shrink collider
        box.size = rollSize;
        box.offset = rollOffset;

        yield return new WaitForSeconds(rollDuration);

        // Restore collider
        box.size = normalSize;
        box.offset = normalOffset;

        isRolling = false;
    }

    // ----------------  ----------------

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}