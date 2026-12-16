using UnityEngine;
using UnityEngine.EventSystems;

public class Target : MonoBehaviour, IPointerDownHandler
{
    public ParticleSystem explosionEffect;
    public int pointValue;

    private Rigidbody targetRb;
    private GameManager gameManager;

    private float minForce = 12.0f;
    private float maxForce = 16.0f;
    private float torqueLimit = 10.0f;
    private float horizontalRange = 4.0f;
    private float spawnY = -2.0f;

    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        gameManager = FindFirstObjectByType<GameManager>();

        transform.position = GetRandomSpawnPos();
        targetRb.AddForce(GetRandomUpwardForce(), ForceMode.Impulse);
        targetRb.AddTorque(GetRandomTorque(), GetRandomTorque(), GetRandomTorque(), ForceMode.Impulse);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (gameManager.isGameActive)
        {
            Destroy(gameObject);
            Instantiate(explosionEffect, transform.position, explosionEffect.transform.rotation);
            gameManager.UpdateScore(pointValue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        if (!gameObject.CompareTag("Bad"))
        {
            gameManager.GameOver();
        }
    }

    private Vector3 GetRandomUpwardForce() => Vector3.up * Random.Range(minForce, maxForce);
    private float GetRandomTorque() => Random.Range(-torqueLimit, torqueLimit);
    private Vector3 GetRandomSpawnPos() => new Vector3(Random.Range(-horizontalRange, horizontalRange), spawnY, 0);
}