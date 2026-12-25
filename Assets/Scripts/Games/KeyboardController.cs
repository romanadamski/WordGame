using Solo.MOST_IN_ONE;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public enum PolishKeyCode
{
    None = 0,
    A1, //Ą
    C1, //Ć
    E1, //Ę
    L1, //Ł
    O1, //Ó
    S1, //Ś
    N1, //Ń
    Z1, //Ż
    Z2 //Ź
}

[Serializable]
public class CustomKeyCode
{
    public KeyCode KeyCode;
    public PolishKeyCode PolishKeyCode;
}

public class KeyboardController : MonoBehaviour
{
    [SerializeField]
    private EventChannelSO eventChannelSO;

    [SerializeField]
    private GameObject polishCharacters;
    
    [SerializeField, Header("Key highlight")]
    private TextMeshProUGUI keyHighlight;
    
    [SerializeField]
    private float keyHighlightPosYOffset = 150f;
    
    [SerializeField]
    private float keyHighlightDuration = 0.15f;

    private KeyController[] keyControllers;
    private Coroutine hightightCoroutine;

    private void Awake()
    {
        keyControllers = GetComponentsInChildren<KeyController>();
        eventChannelSO.OnKeyDown.AddListener(OnKeyDown);
        eventChannelSO.OnGameplayClear.AddListener(Clear);
        keyHighlight.transform.parent.gameObject.SetActive(false);
    }

    private void OnKeyDown(KeyController key)
    {
        ShowKeyHighlight(key);
        MOST_HapticFeedback.Generate(MOST_HapticFeedback.HapticTypes.MediumImpact);
    }

    private void ShowKeyHighlight(KeyController key)
    {
        keyHighlight.text = key.GetComponentInChildren<TextMeshProUGUI>().text;

        keyHighlight.transform.parent.position = key.transform.position + Vector3.up * keyHighlightPosYOffset;
        (keyHighlight.transform.parent as RectTransform).sizeDelta = (key.transform as RectTransform).sizeDelta * 1.2f;

        if (hightightCoroutine != null)
        {
            StopCoroutine(hightightCoroutine);
        }
        hightightCoroutine = StartCoroutine(ShowKeyHighlightCoroutine());
    }

    private IEnumerator ShowKeyHighlightCoroutine()
    {
        keyHighlight.transform.parent.gameObject.SetActive(true);
        yield return new WaitForSeconds(keyHighlightDuration);
        keyHighlight.transform.parent.gameObject.SetActive(false);
    }

    public void ShowKeyboard(LanguageType language)
    {
        gameObject.SetActive(true);
        polishCharacters.SetActive(language == LanguageType.PL);
    }

    public void HideKeyboard()
    {
        gameObject.SetActive(false);
    }

    public void SetColors(List<LetterData> lettersColors)
    {
        foreach (LetterData letter in lettersColors)
        {
            var key = keyControllers.FirstOrDefault(x => letter.Character == (char)x.KeyCode.KeyCode
            || letter.Character == ParseToPolish(x.KeyCode.PolishKeyCode));
            key.SetColor(letter.Color, letter.GuessType);
        }
    }

    private void Clear()
    {
        foreach (var key in keyControllers)
        {
            key.Clear();
        }
    }

    public static char ParseToPolish(PolishKeyCode polishKeyCode)
    {
        return polishKeyCode switch
        {
            PolishKeyCode.None => '\0',
            PolishKeyCode.A1 => 'ą',
            PolishKeyCode.C1 => 'ć',
            PolishKeyCode.E1 => 'ę',
            PolishKeyCode.L1 => 'ł',
            PolishKeyCode.O1 => 'ó',
            PolishKeyCode.S1 => 'ś',
            PolishKeyCode.N1 => 'ń',
            PolishKeyCode.Z1 => 'ż',
            PolishKeyCode.Z2 => 'ź',
            _ => '\0',
        };
    }
}
