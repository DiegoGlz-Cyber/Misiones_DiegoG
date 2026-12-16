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
    [SerializeField] private GameManager gameManager;

    [Header("Retroceso del Arma y Feedback")]
    [SerializeField] private Transform gunTransform;
    [SerializeField] private float recoilDistance = 0.08f;
    [SerializeField] private float recoilRecoverySpeed = 12f;
    [SerializeField] private GameObject hitParticlesPrefab;

    [Header("Audio (Opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip penaltyClip;
    [SerializeField] private AudioClip missClip;

    private float yaw;
    private float pitch;
    private bool canShoot;
    private Vector3 gunInitialLocalPos;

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
        if (targetSpawner == null) targetSpawner = FindFirstObjectByType<TargetSpawner>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (gunTransform != null)
        {
            gunInitialLocalPos = gunTransform.localPosition;
        }
    }

    private void Update()
    {
        if (gunTransform != null)
        {
            gunTransform.localPosition = Vector3.Lerp(
                gunTransform.localPosition,
                gunInitialLocalPos,
                Time.deltaTime * recoilRecoverySpeed
            );
        }

        if (!canShoot) return;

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
        if (gunTransform != null)
        {
            gunTransform.localPosition = gunInitialLocalPos + new Vector3(0f, 0f, -recoilDistance);
        }

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRange))
        {
            if (hit.collider.CompareTag("Target"))
            {
                hit.collider.enabled = false;
                SpawnParticles(hit);
                PlaySound(hitClip);
                Destroy(hit.collider.gameObject);

                if (targetSpawner != null) targetSpawner.SpawnTarget();
                if (gameManager != null) gameManager.RegisterHit();
            }
            else if (hit.collider.CompareTag("Penalty"))
            {
                hit.collider.enabled = false;
                SpawnParticles(hit);
                PlaySound(penaltyClip);
                Destroy(hit.collider.gameObject);

                if (gameManager != null) gameManager.RegisterPenalty();
            }
            else
            {
                PlaySound(missClip);
                if (gameManager != null) gameManager.RegisterMiss();
            }
        }
        else
        {
            PlaySound(missClip);
            if (gameManager != null) gameManager.RegisterMiss();
        }
    }

    private void SpawnParticles(RaycastHit hit)
    {
        if (hitParticlesPrefab != null)
        {
            Instantiate(hitParticlesPrefab, hit.point, Quaternion.LookRotation(hit.normal));
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void SetCanShoot(bool value)
    {
        canShoot = value;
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