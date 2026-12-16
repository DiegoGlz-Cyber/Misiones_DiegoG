using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Referencias de Juego")]
    [SerializeField] private AimController aimController;
    [SerializeField] private TargetSpawner targetSpawner;

    [Header("Paneles UI")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject resultsPanel;

    [Header("Textos HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text accuracyText;

    [Header("Textos Pantalla de Resultados")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalAccuracyText;

    [Header("Ajustes de Ronda")]
    [SerializeField] private float roundDuration = 30f;

    private float timeRemaining;
    private int score;
    private int totalShots;
    private int hits;
    private bool isGameActive;

    private void Start()
    {
        if (aimController == null) aimController = FindFirstObjectByType<AimController>();
        if (targetSpawner == null) targetSpawner = FindFirstObjectByType<TargetSpawner>();

        ShowStartMenu();
    }

    private void Update()
    {
        if (!isGameActive) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateHUD();
            EndGame();
            return;
        }

        UpdateHUD();
    }

    private void ShowStartMenu()
    {
        isGameActive = false;
        if (startPanel != null) startPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (resultsPanel != null) resultsPanel.SetActive(false);

        if (aimController != null)
        {
            aimController.SetCanShoot(false);
            aimController.UnlockCursor();
        }
    }

    public void StartGame()
    {
        score = 0;
        totalShots = 0;
        hits = 0;
        timeRemaining = roundDuration;
        isGameActive = true;

        if (startPanel != null) startPanel.SetActive(false);
        if (resultsPanel != null) resultsPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        UpdateHUD();

        if (targetSpawner != null) targetSpawner.StartSpawning();
        if (aimController != null)
        {
            aimController.SetCanShoot(true);
            aimController.LockCursor();
        }
    }

    public void RegisterHit()
    {
        if (!isGameActive) return;
        score += 100;
        hits++;
        totalShots++;
        UpdateHUD();
    }

    public void RegisterPenalty()
    {
        if (!isGameActive) return;
        score = Mathf.Max(0, score - 50);
        totalShots++;
        UpdateHUD();
    }

    public void RegisterMiss()
    {
        if (!isGameActive) return;
        totalShots++;
        UpdateHUD();
    }

    private void EndGame()
    {
        isGameActive = false;

        if (targetSpawner != null) targetSpawner.StopSpawning();
        if (aimController != null)
        {
            aimController.SetCanShoot(false);
            aimController.UnlockCursor();
        }

        if (hudPanel != null) hudPanel.SetActive(false);
        if (resultsPanel != null) resultsPanel.SetActive(true);

        float finalAccuracy = totalShots > 0 ? ((float)hits / totalShots) * 100f : 0f;

        if (finalScoreText != null)
        {
            finalScoreText.text = $"SCORE: {score}";
        }

        if (finalAccuracyText != null)
        {
            finalAccuracyText.text = $"ACCURACY: {finalAccuracy:F0}% ({hits}/{totalShots})";
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private float GetAccuracy()
    {
        return totalShots > 0 ? ((float)hits / totalShots) * 100f : 100f;
    }

    private void UpdateHUD()
    {
        if (scoreText != null) scoreText.text = $"SCORE: {score}";
        if (timeText != null) timeText.text = $"TIME: {Mathf.CeilToInt(timeRemaining)}s";
        if (accuracyText != null) accuracyText.text = $"ACC: {GetAccuracy():F0}%";
    }
}