using TMPro;
using UnityEngine;

public class TutorialBoxView : View
{
    [SerializeField] private TextMeshProUGUI _text;

    public void Setup(string text)
    {
        _text.text = text;
    }
}