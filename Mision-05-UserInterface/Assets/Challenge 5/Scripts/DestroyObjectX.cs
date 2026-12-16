using UnityEngine;

public class DestroyObjectX : MonoBehaviour
{
    private const float LifetimeSeconds = 2.0f;

    private void Start()
    {
        Destroy(gameObject, LifetimeSeconds);
    }
}