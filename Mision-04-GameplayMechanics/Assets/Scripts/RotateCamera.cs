using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    public float rotationSpeed = 50.0f;
    public InputAction RotateAction;

    private float horizontalInput;

    void Start()
    {
        RotateAction.Enable();
    }

    void Update()
    {
        horizontalInput = RotateAction.ReadValue<float>();
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}