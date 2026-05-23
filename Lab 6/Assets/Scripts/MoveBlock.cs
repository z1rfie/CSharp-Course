using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBlock : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 50f;
    public Key rotateRightKey = Key.R;
    public Key rotateLeftKey = Key.E;
    public Key switchKey = Key.Enter;
    public Key deactivateAllKey = Key.Space;

    public bool isActive = false;
    private static bool allBlocksDeactivated = false;

    private Rigidbody rb;
    private Keyboard keyboard;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        keyboard = Keyboard.current;

        rb.isKinematic = true;
    }

    private void Update()
    {
        if (keyboard != null && keyboard[switchKey].wasPressedThisFrame)
        {
            ToggleActiveState();
        }

        if (keyboard[deactivateAllKey].wasPressedThisFrame)
        {
            allBlocksDeactivated = !allBlocksDeactivated;

            isActive = false;
            rb.isKinematic = true;
        }
    }

    private void FixedUpdate()
    {
        if (isActive)
        {
            HandleMovement();
            HandleRotation();
        }
    }

    public void ToggleActiveState()
    {
        isActive = !isActive;
        rb.isKinematic = !isActive;
    }

    private void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        if (keyboard != null)
        {
            input.x += keyboard.dKey.isPressed ? 1 : 0;
            input.x -= keyboard.aKey.isPressed ? 1 : 0;
            input.y += keyboard.wKey.isPressed ? 1 : 0;
            input.y -= keyboard.sKey.isPressed ? 1 : 0;
        }

        Vector3 movement = new Vector3(input.x, 0f, input.y) * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    private void HandleRotation()
    {
        float rotationDirection = 0f;

        if (keyboard != null)
        {
            if (keyboard[rotateRightKey].isPressed) rotationDirection = 1f;
            if (keyboard[rotateLeftKey].isPressed) rotationDirection = -1f;
        }

        if (rotationDirection != 0f)
        {
            Quaternion deltaRotation = Quaternion.Euler(0, rotationSpeed * rotationDirection * Time.fixedDeltaTime, 0);
            rb.MoveRotation(rb.rotation * deltaRotation);
        }
    }
}
