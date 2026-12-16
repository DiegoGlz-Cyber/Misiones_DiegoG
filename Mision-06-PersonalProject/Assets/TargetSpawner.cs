using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject penaltyPrefab;

    [Header("Configuracion Gridshot")]
    [SerializeField] private bool autoStart = true;
    [SerializeField] private int simultaneousTargets = 3;
    [SerializeField] private float penaltyInterval = 4f;
    [SerializeField] private float penaltyLifetime = 2.5f;

    [Header("Rango de Aparicion (Caja Verde en Scene)")]
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(12f, 4.4f, 0.2f);
    [SerializeField] private float checkRadius = 1.1f;

    private bool isSpawning;

    private void Start()
    {
        if (autoStart)
        {
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        StopSpawning();
        isSpawning = true;

        for (int i = 0; i < simultaneousTargets; i++)
        {
            SpawnTarget();
        }

        InvokeRepeating(nameof(SpawnPenalty), penaltyInterval, penaltyInterval);
    }

    public void StopSpawning()
    {
        isSpawning = false;
        CancelInvoke(nameof(SpawnPenalty));

        ClearByTag("Target");
        ClearByTag("Penalty");
    }

    public void SpawnTarget()
    {
        if (!isSpawning || targetPrefab == null) return;

        Vector3 pos = GetFreePosition();
        Instantiate(targetPrefab, pos, Quaternion.identity);
    }

    private void SpawnPenalty()
    {
        if (!isSpawning || penaltyPrefab == null) return;

        Vector3 pos = GetFreePosition();
        GameObject penalty = Instantiate(penaltyPrefab, pos, Quaternion.identity);
        Destroy(penalty, penaltyLifetime);
    }

    private Vector3 GetFreePosition()
    {
        Vector3 halfSize = spawnAreaSize * 0.5f;
        Vector3 candidate = transform.position;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            candidate = transform.position + new Vector3(
                Random.Range(-halfSize.x, halfSize.x),
                Random.Range(-halfSize.y, halfSize.y),
                Random.Range(-halfSize.z, halfSize.z)
            );

            if (IsPositionFree(candidate))
            {
                return candidate;
            }
        }

        // Respaldo: si tras 20 intentos esta muy lleno, igual spawnea dentro del rango
        return candidate;
    }

    private bool IsPositionFree(Vector3 candidate)
    {
        // Solo evita encimarse con otros objetivos, ignorando paredes y suelo
        Collider[] hits = Physics.OverlapSphere(candidate, checkRadius);
        foreach (Collider col in hits)
        {
            if (col.CompareTag("Target") || col.CompareTag("Penalty"))
            {
                return false;
            }
        }
        return true;
    }

    private void ClearByTag(string tagName)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tagName);
        foreach (GameObject obj in objects)
        {
            Destroy(obj);
        }
    }

    // Dibuja el rango visible en la ventana Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, spawnAreaSize);
    }
}