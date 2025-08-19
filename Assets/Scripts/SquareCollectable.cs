using UnityEngine;

public class SquareCollectable : MonoBehaviour
{
    [SerializeField] float delayForDestroy = 0.2f;
    SpriteRenderer sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            sprite.color = Color.green;
            Destroy(gameObject, delayForDestroy);
            Debug.Log("Good-job!");
            return;
        }
    }
}
