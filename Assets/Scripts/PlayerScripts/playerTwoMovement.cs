using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTwoMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveSpeed = 10;
    private P1StatsManager stats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<P1StatsManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnMove(InputValue input)
    {
        float currentSpeed = moveSpeed;
        if (stats != null)
            currentSpeed = moveSpeed * (1f + stats.speed / 100f); // speed stat is a percent bonus

        rb.linearVelocity = input.Get<Vector2>() * currentSpeed;

    }


}

// updated for rounds
