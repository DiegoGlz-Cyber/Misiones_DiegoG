using UnityEngine;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    public Text CounterText;
    private int count = 0;

    private void Start()
    {
        count = 0;
        if (CounterText != null)
            CounterText.text = "Count : " + count;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != null && other.gameObject != gameObject)
        {
            count += 1;
            if (CounterText != null)
                CounterText.text = "Count : " + count;

            Destroy(other.gameObject, 0.15f);
        }
    }
}