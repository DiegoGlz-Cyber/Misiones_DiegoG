using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    
    public float speed = 15.0f;
    public float xRange = 25.0f;
    public GameObject projectilePrefab;
    public InputAction MoveAction;
    public InputAction ShootAction;
    private Vector2 moveInput;

    void Start()
    {
        MoveAction.Enable();    
        ShootAction.Enable();
    }

    
    void Update()
    {
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);

        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
            
        }
        moveInput = MoveAction.ReadValue<Vector2>();
        transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);    

        if (ShootAction.WasPressedThisFrame())
        {
            Instantiate(projectilePrefab, transform.position,projectilePrefab.transform.rotation);
        }
    }
}
