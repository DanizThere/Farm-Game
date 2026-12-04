using DG.Tweening;
using UnityEngine;

public class PlayerGUI : View
{
    [SerializeField] private StageUI _stageUI;

    [SerializeField] private RectTransform _panel;
    [SerializeField] private float _ancherY = 150f;

    [SerializeField] private float _showDuration = .5f;
    [SerializeField] private float _hideDuration = .9f;
    private float _originalAncherY;

    private void Awake()
    {
        _originalAncherY = _panel.anchoredPosition.y;
    }

    public override void Show()
    {
        _panel.DOAnchorPosY(_ancherY, _showDuration);
    }

    public override void Hide()
    {
        _panel.DOAnchorPosY(_originalAncherY, _hideDuration);
    }
}
