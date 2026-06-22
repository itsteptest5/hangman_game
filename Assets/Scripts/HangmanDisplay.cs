using UnityEngine;
using UnityEngine.UI;

public class HangmanDisplay : MonoBehaviour
{
    [SerializeField] private Image[] hangmanStages;
    [SerializeField] private int maxMistakes = 6;

    private int currentMistakes = 0;

    private void Awake()
    {
        SetStage(0);
    }


    public void SetStage(int stage)
    {
        currentMistakes = Mathf.Clamp(stage, 0, maxMistakes);

        for (int i = 0; i < hangmanStages.Length; i++)
        {
            if (hangmanStages[i] != null)
                hangmanStages[i].gameObject.SetActive(i < currentMistakes);
        }
    }


    public bool AddMistake()
    {
        currentMistakes = Mathf.Min(currentMistakes + 1, maxMistakes);
        SetStage(currentMistakes);
        return currentMistakes >= maxMistakes;
    }

    public void ResetDisplay()
    {
        currentMistakes = 0;
        SetStage(0);
    }

    public int GetMaxMistakes() => maxMistakes;
}