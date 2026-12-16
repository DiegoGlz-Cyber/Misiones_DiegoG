using UnityEngine;
using UnityEngine.UI;

public class DifficultyButtonX : MonoBehaviour
{
    public int difficulty = 1;

    private Button uiButton;
    private GameManagerX manager;

    private void Start()
    {
        uiButton = GetComponent<Button>();
        manager = FindFirstObjectByType<GameManagerX>();

        if (uiButton != null)
        {
            uiButton.onClick.AddListener(HandleDifficultyClick);
        }
    }

    private void HandleDifficultyClick()
    {
        if (manager != null)
        {
            manager.StartGame(difficulty);
        }
    }
}