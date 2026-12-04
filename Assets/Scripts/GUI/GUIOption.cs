using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public abstract class GUIOption : MonoBehaviour
{
    [SerializeField] private Vector3 _selectScale = new Vector3(1.2f, 1.2f, 1.2f);
    [SerializeField] private Button _button;
    private Vector3 _originalScale = Vector3.one;
    private RectTransform _rect;

    private void Awake()
    {
        _rect = transform as RectTransform;
        _originalScale = _rect.localScale;
        _button.onClick.AddListener(OnClick);
    }

    public void OnSelect()
    {
        _rect.DOScale(_selectScale, 1f);
        _button.interactable = true;
    }

    public void OnDeselect()
    {
        _button.interactable = false;
        _rect.DOScale(_originalScale, 1f);
    }


    protected abstract void OnClick();

}
