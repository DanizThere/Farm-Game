using DG.Tweening;
using UnityEngine;

public class PlayerGUI : View
{
    [SerializeField] private TimeSettings _timeSettings;
    [SerializeField] private Texture2D _nightTexture;
    [SerializeField] private Texture2D _dayTexture;
    [SerializeField] private Texture2D _eveningTexture;
    [SerializeField] private Texture2D _morningTexture;

    [SerializeField] private MaskImage _maskImage;

    [Space]
    [SerializeField] private StageView _stageUI;

    [SerializeField] private RectTransform _panel;
    [SerializeField] private float _ancherY = 150f;

    [SerializeField] private float _showDuration = .5f;
    [SerializeField] private float _hideDuration = .9f;
    private float _originalAncherY;
    private TimeManager _timeManager;

    private void Awake()
    {
        _originalAncherY = _panel.anchoredPosition.y;
    }

    private void Start()
    {
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        _timeManager.OnChangeStage += SetTextures;

        SetTextures();
    }

    private void OnDestroy()
    {
        _timeManager.OnChangeStage -= SetTextures;
    }

    private void LateUpdate()
    {
        var progress = GetStageProgress01(_timeManager.CurrentStage);
        _maskImage.lerpTime = progress;
    }

    private void SetTextures()
    {
        switch (_timeManager.CurrentStage)
        {
            case DayStage.Morning:
                _maskImage.firstTexture = _morningTexture;
                _maskImage.secondTexture = _dayTexture;
                break;
            case DayStage.Day:
                _maskImage.firstTexture = _dayTexture;
                _maskImage.secondTexture = _eveningTexture;
                break;
            case DayStage.Evening:
                _maskImage.firstTexture = _eveningTexture;
                _maskImage.secondTexture = _nightTexture;
                break;
            case DayStage.Night:
                _maskImage.firstTexture = _nightTexture;
                _maskImage.secondTexture = _morningTexture;
                break;
        }
    }

    public override void Show()
    {
        _panel.DOAnchorPosY(_ancherY, _showDuration);
    }

    public override void Hide()
    {
        _panel.DOAnchorPosY(_originalAncherY, _hideDuration);
    }

    private float GetStageProgress01(DayStage stage)
    {
        float now = _timeManager.DayProgress; // 0..1, доля суток

        var (start, end) = GetStageBounds(stage);

        // Обработка перехода через полночь (Night: start > end)
        if (end <= start)
            end += 1f;

        float localNow = now;
        if (localNow < start) localNow += 1f; // если мы «после полуночи», сдвигаем

        float length = end - start;
        if (length <= 0f) return 0f;

        return Mathf.Clamp01((localNow - start) / length);
    }

    private (float start, float end) GetStageBounds(DayStage stage)
    {
        float sunrise = _timeSettings.SunriseHour / 24f;
        float sunStay = _timeSettings.SunStayHour / 24f;
        float sunset = _timeSettings.SunsetHour / 24f;

        return stage switch
        {
            DayStage.Morning => (0, sunrise),
            DayStage.Day => (sunrise, sunStay),
            DayStage.Evening => (sunStay, sunset),
            DayStage.Night => (sunset, 1),   // end < start не будет, но localNow покроет
            _ => (0f, 1f)
        };
    }
}
