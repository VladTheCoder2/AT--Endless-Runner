using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Animator anim;
    private bool wasGrounded;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        anim.SetBool("isGrounded", isGrounded);

        //if we just left the ground, trigger jump
        if (wasGrounded && !isGrounded)
        {
            anim.SetTrigger("jump");
        }

        wasGrounded = isGrounded;
    }
}