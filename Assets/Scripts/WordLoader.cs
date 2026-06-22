using System.Collections.Generic;
using UnityEngine;

public class WordLoader : MonoBehaviour
{
    [SerializeField] private string fileName = "words";

    private List<string> allWords = new List<string>();

    private void Awake()
    {
        LoadWords();
    }

    private void LoadWords()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(fileName);
        if (jsonFile == null)
        {
            Debug.LogError($"{fileName}.json не найден");
            return;
        }

        WordList wordList = JsonUtility.FromJson<WordList>(jsonFile.text);
        if (wordList != null && wordList.words != null && wordList.words.Length > 0)
        {
            allWords = new List<string>(wordList.words);
            Debug.Log($"Загружено {allWords.Count} слов.");
        }
        else
        {
            Debug.LogError("Файл пуст ");
        }
    }

    public string GetRandomWord()
    {
        if (allWords.Count == 0)
        {
            Debug.LogError("Нет слов");
            return "игра";
        }

        int index = Random.Range(0, allWords.Count);
        return allWords[index].ToLower();
    }

    [System.Serializable]
    private class WordList
    {
        public string[] words;
    }
}