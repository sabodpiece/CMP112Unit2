using System.Runtime.CompilerServices;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float directionX = 0;
    private float directionY = 0;
    public float speed = 0.0f;

    public Transform cameraTransform;
    public float cameraSensitivity = 0.1f;
    private float cameraX = 0;
    private float cameraY = 0;

    private float verticalAngle = 0f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementDirection = movementValue.Get<Vector2>();
        directionX = movementDirection.x;
        directionY = movementDirection.y;
    }

    void OnLook(InputValue cameraValue)
    {
        Vector2 playerCamera = cameraValue.Get<Vector2>();
        cameraX = playerCamera.x;
        cameraY = playerCamera.y;
    }

    private void FixedUpdate()
    {
        Vector3 playerMovement = (transform.right * directionX + transform.forward * directionY) * speed;
        rb.linearVelocity = new Vector3(playerMovement.x, rb.linearVelocity.y,playerMovement.z);
    }

    private void Update()
    {
        transform.Rotate(0, cameraX * cameraSensitivity, 0);

        verticalAngle -= cameraY * cameraSensitivity;
        verticalAngle = Mathf.Clamp(verticalAngle, -80f, 80f);
        cameraTransform.localEulerAngles = new Vector3(verticalAngle, 0, 0);
    }

}
