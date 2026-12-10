
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public float turnSpeed = 100.0f;

    public InputAction MoveAction;
    public Vector2 moveInput;

    void OnEnable()
    {
        MoveAction.Enable();
    }

    void OnDisable()
    {
        MoveAction.Disable();
    }

    void Update()
    {
        moveInput = MoveAction.ReadValue<Vector2>();

        // Move the vehicle forward and backward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        // Turn the vehicle left and right
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x);
    }
}

