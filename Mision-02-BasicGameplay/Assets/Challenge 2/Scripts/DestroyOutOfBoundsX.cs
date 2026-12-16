using UnityEngine;

public class DestroyOutOfBoundsX : MonoBehaviour
{
    private float leftLimit = -30.0f;
    private float bottomLimit = -5.0f;

    void Update()
    {
        
        if (transform.position.x < leftLimit)
        {
            Destroy(gameObject);
        }
        
        else if (transform.position.y < bottomLimit)
        {
            Destroy(gameObject);
        }
    }
}