using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    private Rigidbody playerRb;
    private float speed = 500.0f;
    private GameObject focalPoint;

    public bool hasPowerup;
    public GameObject powerupIndicator;
    public int powerUpDuration = 5;

    private float normalStrength = 10.0f;
    private float powerupStrength = 25.0f;

    public ParticleSystem smokeParticle;
    public float turboForce = 15.0f;

    public InputAction MoveAction;
    public InputAction BoostAction;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        MoveAction.Enable();
        BoostAction.Enable();
    }

    void Update()
    {
        float verticalInput = MoveAction.ReadValue<float>();
        playerRb.AddForce(focalPoint.transform.forward * verticalInput * speed * Time.deltaTime);

        // Bonus 1: impulso turbo al presionar Espacio con efecto de humo
        if (BoostAction.WasPressedThisFrame())
        {
            playerRb.AddForce(focalPoint.transform.forward * turboForce, ForceMode.Impulse);
            if (smokeParticle != null)
            {
                smokeParticle.Play();
            }
        }

        // Mantiene el indicador debajo del jugador sin rotar con la pelota
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);
            // Corrección 2: inicia la cuenta regresiva del powerup
            StartCoroutine(PowerupCooldown());
        }
    }

    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            // Corrección 1: vector desde el jugador hacia el enemigo para alejarlo
            Vector3 awayFromPlayer = other.gameObject.transform.position - transform.position;

            if (hasPowerup)
            {
                enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            }
            else
            {
                enemyRigidbody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }
        }
    }
}