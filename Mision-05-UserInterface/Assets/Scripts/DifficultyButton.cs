using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    public int difficulty = 1;

    private Button button;
    private GameManager gameManager;

    void Start()
    {
        button = GetComponent<Button>();
        gameManager = FindFirstObjectByType<GameManager>();

        // Registra el método al evento onClick desde código
        button.onClick.AddListener(SelectDifficulty);
    }

    void SelectDifficulty()
    {
        gameManager.StartGame(difficulty);
    }
}