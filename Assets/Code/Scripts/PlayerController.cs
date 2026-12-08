using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    private float directionX = 0;
    private float directionY = 0;
    public float speed = 0.0f;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementDirection = movementValue.Get<Vector2>();
        directionX = movementDirection.x;
        directionY = movementDirection.y;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(directionX * speed, rb.linearVelocity.y, directionY * speed);
    }
}
