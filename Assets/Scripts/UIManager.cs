using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI mistakesText;

    [SerializeField] private Button restartButton;

    [SerializeField] private GameObject gameOverPanel;

    private int score = 0;
    private int totalWords = 0;

    private void Awake()
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (mistakesText != null)
            mistakesText.text = "";
    }

    public void ShowMessage(string message, Color? color = null)
    {
        if (messageText != null)
        {
            messageText.text = message;
            messageText.color = color ?? Color.white;
        }
    }

    public void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }

    public void AddScore(int points = 1)
    {
        score += points;
        UpdateScoreDisplay();
    }

    public void ResetScore()
    {
        score = 0;
        totalWords = 0;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"Счёт: {score}";
    }

    public void UpdateMistakes(int mistakes, int maxMistakes)
    {
        if (mistakesText != null)
            mistakesText.text = $"error: {mistakes}/{maxMistakes}";
    }

    public void ShowGameOver(bool won, string word)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (won)
        {
            ShowMessage($"win", Color.green);
        }
        else
        {
            ShowMessage($"game over: {word.ToUpper()}", Color.red);
        }

        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
    }

    public void HideGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.gameObject.SetActive(false);

        ClearMessage();
    }

    public Button GetRestartButton() => restartButton;
}