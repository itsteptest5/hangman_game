using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class KeyboardManager : MonoBehaviour
{
    [SerializeField] private GameObject letterButtonPrefab;

    [SerializeField] private Transform row1;
    [SerializeField] private Transform row2;
    [SerializeField] private Transform row3;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color usedColor = Color.gray;
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color wrongColor = Color.red;

    private Dictionary<char, Button> buttonComponents = new Dictionary<char, Button>();
    private Dictionary<char, Image> letterImages = new Dictionary<char, Image>();
    private Dictionary<char, RectTransform> buttonRects = new Dictionary<char, RectTransform>();
    private System.Action<char> onLetterSelected;
    private Canvas parentCanvas;

    private readonly string row1Letters = "йцукенгшщзхїґ";
    private readonly string row2Letters = "фівапролджє";
    private readonly string row3Letters = "ячсмитьбю";

    private void Awake()
    {
        parentCanvas = GetComponentInParent<Canvas>();

        SetupRowLayout(row1);
        SetupRowLayout(row2);
        SetupRowLayout(row3);

        CreateKeyboard();
    }

    private void SetupRowLayout(Transform row)
    {
        if (row == null) return;

        HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
            layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();

        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 5;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        RectTransform rt = row as RectTransform;
        if (rt != null)
        {
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 70);
        }
    }

    private void CreateKeyboard()
    {
        CreateRow(row1, row1Letters);
        CreateRow(row2, row2Letters);
        CreateRow(row3, row3Letters);

        Debug.Log($"Кнопок кол-во: {buttonComponents.Count}");

        Canvas.ForceUpdateCanvases();
    }

    private void CreateRow(Transform rowParent, string letters)
    {
        if (rowParent == null || letterButtonPrefab == null) return;

        foreach (char letter in letters)
        {
            GameObject btnObj = Instantiate(letterButtonPrefab, rowParent);
            Button btn = btnObj.GetComponent<Button>();
            TextMeshProUGUI tmp = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            Image img = btnObj.GetComponent<Image>();
            RectTransform rt = btnObj.GetComponent<RectTransform>();

            if (tmp != null)
                tmp.text = letter.ToString().ToUpper();

            if (img != null)
                img.type = Image.Type.Simple;

            char capturedLetter = letter;

            btn.onClick.AddListener(() => OnLetterClicked(capturedLetter));

            EventTrigger trigger = btnObj.GetComponent<EventTrigger>();
            if (trigger == null)
                trigger = btnObj.AddComponent<EventTrigger>();
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerClick;
            entry.callback.AddListener((data) => OnLetterClicked(capturedLetter));
            trigger.triggers.Add(entry);

            buttonComponents[letter] = btn;
            letterImages[letter] = img;
            buttonRects[letter] = rt;
        }
    }

    private void OnGUI()
    {
        if (onLetterSelected == null) return;
        if (Event.current.type != EventType.MouseDown || Event.current.button != 0) return;

        Vector2 guiMousePos = Event.current.mousePosition;
        float screenHeight = Screen.height;
        Vector2 screenPos = new Vector2(guiMousePos.x, screenHeight - guiMousePos.y);

        foreach (var kvp in buttonRects)
        {
            if (buttonComponents[kvp.Key] == null || !buttonComponents[kvp.Key].interactable)
                continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(kvp.Value, screenPos, null))
            {
                OnLetterClicked(kvp.Key);
                Event.current.Use();
                return;
            }
        }
    }

    private void OnLetterClicked(char letter)
    {
        Debug.Log($"клик буква: {letter}");
        onLetterSelected?.Invoke(letter);
    }

    public void SetOnLetterSelected(System.Action<char> callback)
    {
        onLetterSelected = callback;
    }

    public void SetLetterUsed(char letter, bool wasCorrect)
    {
        char lowerLetter = char.ToLower(letter);

        if (buttonComponents.ContainsKey(lowerLetter))
        {
            Button btn = buttonComponents[lowerLetter];
            btn.interactable = false;

            if (letterImages.ContainsKey(lowerLetter) && letterImages[lowerLetter] != null)
            {
                letterImages[lowerLetter].color = wasCorrect ? correctColor : wrongColor;
            }
        }
    }

    public void ResetKeyboard()
    {
        foreach (var kvp in buttonComponents)
        {
            kvp.Value.interactable = true;
            if (letterImages.ContainsKey(kvp.Key) && letterImages[kvp.Key] != null)
                letterImages[kvp.Key].color = normalColor;
        }
    }

    public bool HasLetter(char letter)
    {
        return buttonComponents.ContainsKey(char.ToLower(letter));
    }
}