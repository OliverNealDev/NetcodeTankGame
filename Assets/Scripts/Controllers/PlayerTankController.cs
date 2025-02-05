using Unity.Netcode;
using UnityEngine;

public class PlayerTankController : NetworkBehaviour
{
    // Tank movement settings
    [Header("Movement Settings")]
    public float moveSpeed = 10f;          // Max speed for forward/backward movement
    public float turnSpeed = 100f;         // Max steering speed for turning
    public float moveAcceleration = 5f;    // Acceleration rate for movement
    public float turnAcceleration = 5f;    // Acceleration rate for steering

    // Tank Rigidbody and Transform References
    [Header("Tank References")]
    public Transform tankBody;             // Reference to the tank body

    // Private variables for Rigidbody, input, and movement
    private Rigidbody rb;                  // Rigidbody component for physics
    private float moveInput;               // Input for forward/backward movement
    private float turnInput;               // Input for steering left/right
    private float currentMoveVelocity = 0f; // Current velocity for movement
    private float currentTurnVelocity = 0f; // Current angular velocity for turning

    void Start()
    {
        // Get the Rigidbody component attached to the tank
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Only process input if this is the local player
        if (!IsOwner) return;
        if (UIController.instance.currentState != MenuState.InGame) return;

        // Get input for movement and steering
        moveInput = Input.GetAxis("Vertical");  // W/S keys or left stick up/down
        turnInput = Input.GetAxis("Horizontal"); // A/D keys or left stick left/right
    }

    void FixedUpdate()
    {
        // Only process movement if this is the local player
        if (!IsOwner) return;
        if (UIController.instance.currentState != MenuState.InGame) return;

        // Apply movement acceleration smoothly based on input
        ApplyMovement();

        // Apply steering (rotation) acceleration smoothly based on input
        ApplySteering();
    }

    // Applies movement velocity based on input
    void ApplyMovement()
    {
        if (moveInput != 0)
        {
            // Smoothly accelerate or decelerate the movement velocity
            currentMoveVelocity = Mathf.MoveTowards(currentMoveVelocity, moveInput * moveSpeed, moveAcceleration * Time.fixedDeltaTime);
            //Debug.Log("Move input: " + currentMoveVelocity);
        }
        else
        {
            // Smoothly decelerate to a stop when no input is given
            currentMoveVelocity = Mathf.MoveTowards(currentMoveVelocity, 0f, moveAcceleration * Time.fixedDeltaTime);
            //Debug.Log("Decelerating: " + currentMoveVelocity);
        }

        // Calculate and apply the movement velocity (move tank forward/backward)
        Vector3 moveVelocity = -transform.up * currentMoveVelocity;
        rb.linearVelocity = new Vector3(moveVelocity.x, rb.linearVelocity.y, moveVelocity.z);  // Keep current Y velocity (gravity)
        //Debug.Log("Move Velocity: " + moveVelocity);
    }

    // Applies steering (rotation) based on input
    void ApplySteering()
    {
        if (turnInput != 0)
        {
            // Smoothly accelerate or decelerate the steering velocity
            currentTurnVelocity = Mathf.MoveTowards(currentTurnVelocity, turnInput * turnSpeed, turnAcceleration * Time.fixedDeltaTime);
        }
        else
        {
            // Smoothly decelerate the steering when no input is given
            currentTurnVelocity = Mathf.MoveTowards(currentTurnVelocity, 0f, turnAcceleration * Time.fixedDeltaTime);
        }

        // Apply the rotation (steering) to the tank
        float turnAmount = currentTurnVelocity * Time.fixedDeltaTime;
        rb.angularVelocity = new Vector3(0f, turnAmount, 0f);
    }
}
