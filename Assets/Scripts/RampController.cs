using UnityEngine;

public class FloorController : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    private Rigidbody2D rb;
    float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.LogError("Rigidbody2D is null");
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new(horizontalInput * speed, 0);
    }
    
   
}
