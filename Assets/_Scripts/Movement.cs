using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Components")]
    GameObject camera;
    public GameObject camY;
    Rigidbody rb;

    [Header("Input System")]
    Vector2 moveInput;
    Vector2 lookInput;

    [Header("Movement Values")]
    public float speed;

    [Header("Camera Values")]
    float xRotation;
    public float sensitivity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        camera = GameObject.FindGameObjectWithTag("MainCamera");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void FixedUpdate()
    {
        ////movement
        //Vector3 moveDir = transform.forward * moveInput.y + transform.right * moveInput.x;
        //moveDir.Normalize();
        ////rb.linearVelocity = moveDir * speed;

        //rb.AddForce(moveDir * speed, ForceMode.Force);

        // Calculate movement direction based on input
        Vector3 moveDir = camY.transform.forward * moveInput.y + camY.transform.right * moveInput.x;
        moveDir.Normalize(); // Ensures diagonal movement isn't faster

        // Apply speed to horizontal movement
        Vector3 targetVelocity = moveDir * speed;

        // Isolate current horizontal velocity
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // If there is input, apply movement; otherwise, let friction slow you down or clamp existing velocity
        if (moveInput.sqrMagnitude > 0.01f)
        {
            horizontalVel = targetVelocity;
        }

        // Clamp the horizontal velocity magnitude to your speed limit
        if (horizontalVel.magnitude > speed)
        {
            horizontalVel = horizontalVel.normalized * speed;
        }

        // Recombine with the vertical velocity (gravity/falling)
        rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);

    }

    private void Update()
    {
        //Looking
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90, 90);

        camera.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        camY.transform.Rotate(Vector3.up * mouseX);
    }

    public void GetMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void GetLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}
