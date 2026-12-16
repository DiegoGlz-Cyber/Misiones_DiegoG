using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class TargetX : MonoBehaviour, IPointerDownHandler
{
    public int pointValue;
    public GameObject explosionFx;
    public float timeOnScreen = 1.0f;

    private GameManagerX manager;

    private void Start()
    {
        manager = FindFirstObjectByType<GameManagerX>();
        StartCoroutine(RetireTargetAfterDelay());
    }

    // Se dispara únicamente al hacer clic sobre el Collider del objetivo en Unity 6.3
    public void OnPointerDown(PointerEventData eventData)
    {
        if (manager == null || !manager.isGameActive) return;

        manager.UpdateScore(pointValue);
        SpawnExplosion();
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignora roces con otros objetivos que nazcan en la misma casilla
        if (other.GetComponent<TargetX>() != null) return;

        Destroy(gameObject);

        if (manager != null && manager.isGameActive && !gameObject.CompareTag("Bad"))
        {
            manager.GameOver();
        }
    }

    private IEnumerator RetireTargetAfterDelay()
    {
        yield return new WaitForSeconds(timeOnScreen);

        if (manager != null && manager.isGameActive)
        {
            // Empuja el objetivo hacia atrás para que active el Sensor del tablero
            transform.Translate(Vector3.forward * 5.0f, Space.World);
        }
    }

    private void SpawnExplosion()
    {
        if (explosionFx != null)
        {
            Instantiate(explosionFx, transform.position, explosionFx.transform.rotation);
        }
    }
}