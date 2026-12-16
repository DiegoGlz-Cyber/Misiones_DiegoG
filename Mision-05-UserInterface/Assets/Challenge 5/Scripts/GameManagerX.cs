using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerX : MonoBehaviour
{
    [Header("Referencias de UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI timerText;
    public GameObject titleScreen;
    public Button restartButton;

    [Header("Configuración de Juego")]
    public List<GameObject> targetPrefabs;
    public bool isGameActive;

    private int currentScore;
    private float spawnInterval = 1.5f;
    private float remainingTime = 60.0f;

    // Parámetros de la cuadrícula 4x4 del tablero
    private const float CellSpacing = 2.5f;
    private const float GridOrigin = -3.75f;
    private const int GridDimension = 4;

    public void StartGame(int difficulty)
    {
        int safeDifficulty = Mathf.Max(1, difficulty);
        spawnInterval /= safeDifficulty;

        currentScore = 0;
        remainingTime = 60.0f;
        isGameActive = true;

        if (titleScreen != null)
        {
            titleScreen.SetActive(false);
        }

        UpdateScore(0);
        RefreshTimerUI();
        StartCoroutine(SpawnLoop());
    }

    private void Update()
    {
        if (!isGameActive) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            RefreshTimerUI();
            GameOver();
            return;
        }

        RefreshTimerUI();
    }

    private IEnumerator SpawnLoop()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (isGameActive && targetPrefabs.Count > 0)
            {
                int randomIndex = Random.Range(0, targetPrefabs.Count);
                GameObject selectedPrefab = targetPrefabs[randomIndex];
                Instantiate(selectedPrefab, GetRandomGridPosition(), selectedPrefab.transform.rotation);
            }
        }
    }

    private Vector3 GetRandomGridPosition()
    {
        float posX = GridOrigin + Random.Range(0, GridDimension) * CellSpacing;
        float posY = GridOrigin + Random.Range(0, GridDimension) * CellSpacing;
        return new Vector3(posX, posY, 0f);
    }

    public void UpdateScore(int pointsToAdd)
    {
        currentScore += pointsToAdd;

        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
        }
    }

    private void RefreshTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(remainingTime)}";
        }
    }

    public void GameOver()
    {
        isGameActive = false;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}