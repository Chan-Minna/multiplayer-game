using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveSpeed = 10;
    private P1StatsManager stats;
    private Vector2 velocity; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<P1StatsManager>();
        velocity = Vector2.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = velocity;
    }

    public void OnMove(InputValue input)
    {
        float currentSpeed = moveSpeed;
        if (stats != null)
            currentSpeed = moveSpeed * (1f + stats.speed / 100f); // speed stat is a percent bonus

        velocity = input.Get<Vector2>() * currentSpeed;


    }


}

// updated for rounds
