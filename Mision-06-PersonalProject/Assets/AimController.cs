using UnityEngine;
using UnityEngine.InputSystem;

public class AimController : MonoBehaviour
{
    [Header("Controles (Input System 6.3)")]
    [SerializeField] private InputAction lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
    [SerializeField] private InputAction shootAction = new InputAction("Shoot", InputActionType.Button, "<Mouse>/leftButton");

    [Header("Ajustes de Camara")]
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float maxYaw = 55f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 35f;

    [Header("Disparo")]
    [SerializeField] private float maxRange = 100f;

    private float yaw;
    private float pitch;

    private void OnEnable()
    {
        lookAction.Enable();
        shootAction.Enable();
    }

    private void OnDisable()
    {
        lookAction.Disable();
        shootAction.Disable();
    }

    private void Start()
    {
        LockCursor();
    }

    private void Update()
    {
        // Liberar cursor con Esc
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockCursor();
            return;
        }

        // Si el cursor esta libre, un clic vuelve a bloquearlo sin disparar
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (shootAction.WasPressedThisFrame())
            {
                LockCursor();
            }
            return;
        }

        HandleLook();

        if (shootAction.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    private void HandleLook()
    {
        Vector2 delta = lookAction.ReadValue<Vector2>();

        yaw += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;

        yaw = Mathf.Clamp(yaw, -maxYaw, maxYaw);
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void Shoot()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRange))
        {
            Debug.Log($"Impacto en: {hit.collider.name} | Posicion: {hit.point}");
        }
        else
        {
            Debug.Log("Disparo fallado (sin impacto)");
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}