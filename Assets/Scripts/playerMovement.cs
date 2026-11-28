using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveSpeed = 10;
    private int health = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnMove(InputValue input)
    {
        rb.linearVelocity = input.Get<Vector2>() * moveSpeed;

    }

    public void OnHit()
    {
        if (health <= 1)
        {
            gameObject.SetActive(false);
            return;
        }

        health--;
        Debug.Log(gameObject.name + "player hit, " + health + "hearts remaining");
    }
}
