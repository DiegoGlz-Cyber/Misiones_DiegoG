using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    public InputAction SpawnDogAction;

    private float cooldown = 1.0f;
    private float nextSpawnTime = 0.0f;

    void Start()
    {
        SpawnDogAction.Enable();
    }

    void Update()
    {
        
        if (SpawnDogAction.WasPressedThisFrame() && Time.time >= nextSpawnTime)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            nextSpawnTime = Time.time + cooldown;
        }
    }
}