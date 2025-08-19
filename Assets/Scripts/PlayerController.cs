using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 6f;
    bool isGrounded = false;
    private Rigidbody2D rb;
   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.Log("Rigidbody2D is null");
    }
    void Update()
    {
        HandleJump();
    }

    private void HandleJump()
    {
        if (isGrounded)
        {
            isGrounded = false;
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new(rb.linearVelocityX, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
