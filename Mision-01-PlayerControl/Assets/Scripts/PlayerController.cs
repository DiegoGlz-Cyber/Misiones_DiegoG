using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   [SerializeField] private float speed = 5.0f;
   [SerializeField] private float turnspeed = 100f;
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