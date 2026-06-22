using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private WordLoader wordLoader;
    [SerializeField] private WordDisplay wordDisplay;
    [SerializeField] private HangmanDisplay hangmanDisplay;
    [SerializeField] private KeyboardManager keyboardManager;
    [SerializeField] private UIManager uiManager;

    [SerializeField] private float delayBeforeNextGame = 2f;

    private string currentWord = "";
    private int mistakes = 0;
    private bool isGameActive = false;

    private void Start()
    {
        if (keyboardManager != null)
            keyboardManager.SetOnLetterSelected(OnLetterSelected);

        if (uiManager != null && uiManager.GetRestartButton() != null)
            uiManager.GetRestartButton().onClick.AddListener(RestartGame);

        StartNewGame();
    }

    private void OnGUI()
    {
        if (!isGameActive) return;
        if (Event.current.type == EventType.KeyDown && Event.current.character != 0)
        {
            char c = Event.current.character;
            char lowerChar = char.ToLower(c);

            if (IsUkrainianLetter(lowerChar))
            {
                OnLetterSelected(lowerChar);
                Event.current.Use();
            }
        }
    }

    private void StartNewGame()
    {
        isGameActive = true;
        mistakes = 0;

        if (hangmanDisplay != null)
            hangmanDisplay.ResetDisplay();

        if (keyboardManager != null)
            keyboardManager.ResetKeyboard();

        if (uiManager != null)
        {
            uiManager.HideGameOver();
            uiManager.UpdateMistakes(0, hangmanDisplay != null ? hangmanDisplay.GetMaxMistakes() : 6);
        }

        if (wordLoader != null)
        {
            currentWord = wordLoader.GetRandomWord();
            Debug.Log($"слово: {currentWord}");
        }

        if (wordDisplay != null)
            wordDisplay.SetWord(currentWord);
    }

    private void OnLetterSelected(char letter)
    {
        if (!isGameActive) return;
        char lowerLetter = char.ToLower(letter);

        if (keyboardManager != null && !keyboardManager.HasLetter(lowerLetter))
            return;

        bool found = false;
        if (wordDisplay != null)
        {
            found = wordDisplay.TryRevealLetter(lowerLetter);
        }

        if (keyboardManager != null)
            keyboardManager.SetLetterUsed(lowerLetter, found);

        if (found)
        {
            if (wordDisplay != null && wordDisplay.IsWordRevealed())
            {
                OnWin();
            }
        }
        else
        {
            mistakes++;
            if (uiManager != null && hangmanDisplay != null)
                uiManager.UpdateMistakes(mistakes, hangmanDisplay.GetMaxMistakes());

            if (hangmanDisplay != null && hangmanDisplay.AddMistake())
            {
                OnLose();
            }
        }
    }

    private void OnWin()
    {
        isGameActive = false;

        if (uiManager != null)
        {
            uiManager.AddScore();
            uiManager.ShowGameOver(true, currentWord);
        }

        StartCoroutine(AutoNextGame());
    }

    private void OnLose()
    {
        isGameActive = false;

        if (wordDisplay != null)
            wordDisplay.RevealAll();

        if (uiManager != null)
        {
            uiManager.ShowGameOver(false, currentWord);
        }
    }

    private IEnumerator AutoNextGame()
    {
        yield return new WaitForSeconds(delayBeforeNextGame);
        StartNewGame();
    }

    public void RestartGame()
    {
        StopAllCoroutines();
        StartNewGame();
    }

    private bool IsUkrainianLetter(char c)
    {
        string ukrLetters = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
        return ukrLetters.Contains(c.ToString().ToLower());
    }
}