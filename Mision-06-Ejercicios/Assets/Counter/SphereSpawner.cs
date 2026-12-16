using UnityEngine;

public class SphereSpawner : MonoBehaviour
{
    [SerializeField] private GameObject spherePrefab;
    [SerializeField] private float spawnInterval = 1.0f;
    [SerializeField] private float spawnRange = 8f;

    private Vector3 rightDir;

    void Start()
    {
        rightDir = Camera.main != null ? Camera.main.transform.right : Vector3.right;
        rightDir.y = 0f;
        rightDir.Normalize();
        InvokeRepeating(nameof(SpawnSphere), 0.5f, spawnInterval);
    }

    void SpawnSphere()
    {
        if (spherePrefab == null) return;
        Vector3 spawnPos = transform.position + rightDir * Random.Range(-spawnRange, spawnRange);
        GameObject obj = Instantiate(spherePrefab, spawnPos, Quaternion.identity);
        Destroy(obj, 6f);
    }
}