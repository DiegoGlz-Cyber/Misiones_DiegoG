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

    [Header("Disparo y Referencias")]
    [SerializeField] private float maxRange = 100f;
    [SerializeField] private TargetSpawner targetSpawner;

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
        if (targetSpawner == null)
        {
            targetSpawner = FindFirstObjectByType<TargetSpawner>();
        }
        LockCursor();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockCursor();
            return;
        }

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
            if (hit.collider.CompareTag("Target"))
            {
                hit.collider.enabled = false;
                Destroy(hit.collider.gameObject);
                if (targetSpawner != null) targetSpawner.SpawnTarget();
                Debug.Log("Acierto! +100 puntos");
            }
            else if (hit.collider.CompareTag("Penalty"))
            {
                hit.collider.enabled = false;
                Destroy(hit.collider.gameObject);
                Debug.Log("Penalizacion! -50 puntos");
            }
            else
            {
                Debug.Log($"Disparo fallado (impacto en {hit.collider.name})");
            }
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