using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   public float speed = 5.0f;
   public float turnspeed = 100f;
   public InputAction MoveAction;
   private Vector2 moveInput;

    void Start()
    {
        MoveAction.Enable();
    }
    void Update()
    {
        moveInput =MoveAction.ReadValue<Vector2>();

        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        transform.Rotate(Vector3.up * Time.deltaTime * turnspeed * moveInput.x);
    }
}