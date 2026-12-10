using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame

    public float speed = 5.0f; // Speed of the vehicle

    public float turnspeed;

    public InputAction MoveAction;
    public Vector2 moveInput;
    void Update()
    {
        moveInput = MoveAction.ReadValue<Vector2>();

        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
        transform.Translate(Vector3.right * Time.deltaTime * turnspeed * moveInput.x);
    }
}
