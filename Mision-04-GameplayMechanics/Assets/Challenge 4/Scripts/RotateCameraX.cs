using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCameraX : MonoBehaviour
{
    public float speed = 200.0f;
    public GameObject player;
    public InputAction RotateAction;

    void Start()
    {
        RotateAction.Enable();
    }

    void Update()
    {
        float horizontalInput = RotateAction.ReadValue<float>();
        transform.Rotate(Vector3.up, horizontalInput * speed * Time.deltaTime);

        // Mantiene el pivote de la cámara siguiendo al jugador
        transform.position = player.transform.position;
    }
}