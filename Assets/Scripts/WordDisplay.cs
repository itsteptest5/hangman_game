using TMPro;
using UnityEngine;

public class WordDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI wordText;
    [SerializeField] private string letterSeparator = " ";
    [SerializeField] private char hiddenChar = '_';

    private string currentWord = "";
    private bool[] revealedLetters;

    private void Awake()
    {
        if (wordText == null)
            wordText = GetComponent<TextMeshProUGUI>();
    }

    public void SetWord(string word)
    {
        currentWord = word.ToLower();
        revealedLetters = new bool[currentWord.Length];
        UpdateDisplay();
    }

    public bool TryRevealLetter(char letter)
    {
        if (string.IsNullOrEmpty(currentWord)) return false;

        char lowerLetter = char.ToLower(letter);
        bool found = false;

        for (int i = 0; i < currentWord.Length; i++)
        {
            if (currentWord[i] == lowerLetter && !revealedLetters[i])
            {
                revealedLetters[i] = true;
                found = true;
            }
        }

        if (found) UpdateDisplay();
        return found;
    }

    public bool IsWordRevealed()
    {
        if (revealedLetters == null) return false;
        foreach (bool revealed in revealedLetters)
        {
            if (!revealed) return false;
        }

        return true;
    }

    public void RevealAll()
    {
        if (revealedLetters == null) return;
        for (int i = 0; i < revealedLetters.Length; i++)
            revealedLetters[i] = true;
        UpdateDisplay();
    }

    public string GetCurrentWord() => currentWord;

    private void UpdateDisplay()
    {
        if (wordText == null || string.IsNullOrEmpty(currentWord)) return;

        string display = "";
        for (int i = 0; i < currentWord.Length; i++)
        {
            display += revealedLetters[i] ? currentWord[i].ToString() : hiddenChar.ToString();
            if (i < currentWord.Length - 1) display += letterSeparator;
        }

        wordText.text = display;
    }
}