using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using TMPro;

public class HandleButtonClicks : MonoBehaviour
{
    [SerializeField] private Button[] buttons;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color wrongColor = Color.red;
    [Tooltip("Sequence of button indices (0-based) that the player must click")] [SerializeField]
    private int[] targetSequence = new int[] { 1, 0, 2 };
    [SerializeField] private UnityEvent onCorrectSequence;

    private List<int> userSequence = new List<int>();
    private Image[] images;
    [SerializeField] private string combinedText = "";
    [SerializeField] TextMeshProUGUI myCodeText;

    public string CombinedText => combinedText;

    void Awake()
    {
        if (buttons == null || buttons.Length == 0) return;
        images = new Image[buttons.Length];
        for (int i = 0; i < buttons.Length; i++)
        {
            var b = buttons[i];
            if (b == null) continue;
            images[i] = b.GetComponent<Image>();
            int index = i;
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => RegisterButton(index));
            if (images[i] != null) images[i].color = defaultColor;
        }
    }

    void Update()
    {
        myCodeText.text = combinedText;
    }

    public void RegisterButton(int index)
    {
        // append the button's visible text to combinedText
        string btnText = GetButtonText(index);
        if (!string.IsNullOrEmpty(btnText))
        {
            if (!string.IsNullOrEmpty(combinedText)) combinedText += "\n";
            combinedText += btnText;
        }

        userSequence.Add(index);
        int pos = userSequence.Count - 1;

        if (targetSequence == null || pos >= targetSequence.Length)
        {
            MarkWrong(index);
            Invoke(nameof(OnWrongClick), 0.5f);
            return;
        }

        if (userSequence[pos] == targetSequence[pos])
        {
            MarkCorrect(index);
            if (userSequence.Count == targetSequence.Length)
            {
                onCorrectSequence?.Invoke();
                Invoke(nameof(OnCorrectClick), 0.5f);
            }
        }
        else
        {
            MarkWrong(index);
            Invoke(nameof(OnWrongClick), 0.5f);
        }
    }

    void MarkCorrect(int i)
    {
        if (images == null || i < 0 || i >= images.Length) return;
        if (images[i] != null) images[i].color = correctColor;
    }

    void MarkWrong(int i)
    {
        if (images == null || i < 0 || i >= images.Length) return;
        if (images[i] != null) images[i].color = wrongColor;
    }

    public void ResetSequence()
    {
        userSequence.Clear();
        combinedText = "";
        if (images == null) return;
        for (int i = 0; i < images.Length; i++)
            if (images[i] != null) images[i].color = defaultColor;
    }

    void OnWrongClick()
    {
        userSequence.Clear();
        combinedText = "";
        if (images == null) return;
        for (int i = 0; i < images.Length; i++)
            if (images[i] != null) images[i].color = defaultColor;
    }

    void OnCorrectClick()
    {
        userSequence.Clear();
        // Keep combinedText - don't clear after correct sequence
        if (images == null) return;
        for (int i = 0; i < images.Length; i++)
            if (images[i] != null) images[i].color = defaultColor;
    }

    string GetButtonText(int i)
    {
        if (buttons == null || i < 0 || i >= buttons.Length) return "";
        var b = buttons[i];
        if (b == null) return "";
        var uiText = b.GetComponentInChildren<UnityEngine.UI.Text>();
        if (uiText != null) return uiText.text;

        // Try TextMeshPro via reflection to avoid requiring the namespace
        var tmpType = Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro");
        if (tmpType != null)
        {
            var tmp = b.GetComponentInChildren(tmpType);
            if (tmp != null)
            {
                var prop = tmpType.GetProperty("text");
                if (prop != null)
                {
                    var val = prop.GetValue(tmp) as string;
                    return val ?? "";
                }
            }
        }

        return b.name;
    }

    public void DestructionSequence() 
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            var b = buttons[i];
            if (b == null) continue;
            Destroy(b);
        }
        Destroy(myCodeText);
    }
}

