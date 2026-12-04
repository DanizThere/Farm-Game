using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimeManager : MonoBehaviour, IService, IPauseable
{
    public float DayProgress => (float)_timeService.CurrentTime.TimeOfDay.TotalSeconds / 86400f;
    public DateTime CurrentTime => _timeService.CurrentTime;
    public DayStage CurrentStage => _timeService.CurrentDayStage;

    public float TimeScale { get; set; } = 1f;

    public event Action OnChangeStage
    {
        add => _timeService.OnChangeStage += value;
        remove => _timeService.OnChangeStage -= value;
    }

    public event Action OnDay
    {
        add => _timeService.OnDay += value;
        remove => _timeService.OnDay -= value;
    }

    public event Action OnSunrise
    {
        add => _timeService.OnSunrise += value;
        remove => _timeService.OnSunrise -= value;
    }

    public event Action OnSunset
    {
        add => _timeService.OnSunset += value;
        remove => _timeService.OnSunset -= value;
    }

    public event Action OnHourChange
    {
        add => _timeService.OnHourChange += value;
        remove => _timeService.OnHourChange -= value;
    }

    public event Action OnDayChange
    {
        add => _timeService.OnDayChange += value;
        remove => _timeService.OnDayChange -= value;
    }

    [SerializeField] private TimeSettings _timeSettings;

    [SerializeField] private Light _sun;
    [SerializeField] private Light _moon;

    [SerializeField] private AnimationCurve _lightIntensityCurve;
    [SerializeField] private float _maxSunIntensity = 1f;
    [SerializeField] private float _maxMoonIntensity = .5f;

    [SerializeField] private Gradient _color;
    [SerializeField] private Volume _volume;

    [SerializeField] private float _radius = 100f;
    [SerializeField] private bool _shouldStopAfterChangeDayStage = false;

    [SerializeField] private Material _morningSkybox;
    [SerializeField] private Material _daySkybox;
    [SerializeField] private Material _eveningSkybox;
    [SerializeField] private Material _nightSkybox;

    private Material _currentMaterial;
    private Material _nextMaterial;

    private ColorAdjustments _colorAdjustments;

    private TimeService _timeService;
    private bool _isTicking = true;

    private void Update()
    {
        if (_timeService == null) return;

        UpdateTimeOfDay();
        RotateSun();
        UpdateLightSettings();
        UpdateSkybox();
    }

    public void SetTimeScale(float timeScale)
    {
        TimeScale = timeScale;
    }

    public void Setup(TimeSerialize timeSerialize = null)
    {
        var timeSettings = Instantiate(_timeSettings);
        if (timeSerialize != null)
        {
            timeSettings.TimeMultiplier = timeSerialize.TimeMultiplier;
            timeSettings.SunsetHour = timeSerialize.SunsetHour;
            timeSettings.SunStayHour = timeSerialize.SunStayHour;
            timeSettings.SunriseHour = timeSerialize.SunriseHour;
            timeSettings.StartHour = timeSerialize.StartHour;
            timeSettings.StartDate = timeSerialize.CurrentDate;
        }

        _timeService = new(timeSerialize == null ? _timeSettings : timeSettings);
        GetVolume();
        SetSkybox();

        OnChangeStage += () =>
        {
            switch (CurrentStage)
            {
                case DayStage.Morning:
                    _currentMaterial = _morningSkybox;
                    _nextMaterial = _daySkybox;
                    break;
                case DayStage.Day:
                    _currentMaterial = _daySkybox;
                    _nextMaterial = _eveningSkybox;
                    break;
                case DayStage.Evening:
                    _currentMaterial = _eveningSkybox;
                    _nextMaterial = _nightSkybox;
                    break;
                case DayStage.Night:
                    _currentMaterial = _nightSkybox;
                    _nextMaterial = _morningSkybox;
                    break;
            }


            if (_shouldStopAfterChangeDayStage)
            {
                SetUpdateTime(false);
            }
        };
    }

    public void EnableTick()
    {
        SetUpdateTime(true);
    }

    private void UpdateSkybox()
    {
        float t = GetStageProgress01(CurrentStage);

        RenderSettings.skybox.Lerp(_currentMaterial, _nextMaterial, t);
        DynamicGI.UpdateEnvironment();
    }

    private float GetStageProgress01(DayStage stage)
    {
        float now = DayProgress; // 0..1, доля суток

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

    private void SetSkybox()
    {
        switch (CurrentStage)
        {
            case DayStage.Morning:
                _currentMaterial = _morningSkybox;
                _nextMaterial = _daySkybox;
                break;
            case DayStage.Day:
                _currentMaterial = _daySkybox;
                _nextMaterial = _eveningSkybox;
                break;
            case DayStage.Evening:
                _currentMaterial = _eveningSkybox;
                _nextMaterial = _nightSkybox;
                break;
            case DayStage.Night:
                _currentMaterial = _nightSkybox;
                _nextMaterial = _morningSkybox;
                break;
        }

        RenderSettings.skybox = _currentMaterial;
    }

    private void SetUpdateTime(bool set)
    {
        _isTicking = set;
    }

    public void SkipHours(float hours)
    {
        _timeService.SkipHours(hours);
    }

    public void SpeedUp(float multiplier = 2f)
    {
        _timeService.SpeedUp(multiplier);
    }

    public void ResetSpeed()
    {
        _timeService.ResetSpeed();
    }

    public DateTime GetDate()
    {
        return _timeService.CurrentTime;
    }

    private void UpdateLightSettings()
    {
        var dotProduct = Vector3.Dot(_sun.transform.forward, Vector3.down);

        _sun.intensity = Mathf.Lerp(0, _maxSunIntensity, _lightIntensityCurve.Evaluate(dotProduct));
        _moon.intensity = Mathf.Lerp(_maxMoonIntensity, 0, _lightIntensityCurve.Evaluate(dotProduct));

        if (_colorAdjustments == null) return;

        _colorAdjustments.colorFilter.value = _color.Evaluate(_lightIntensityCurve.Evaluate(dotProduct));
    }

    private void UpdateTimeOfDay()
    {
        if (!_isTicking) return;
        _timeService.UpdateTime(Time.deltaTime * TimeScale, false);
    }

    private void RotateSun()
    {
        var rotation = _timeService.CalculateSunAngle();
        var position = _timeService.CalculateSunPosition(_radius);
        _sun.transform.rotation = Quaternion.AngleAxis(rotation, Vector3.right);
        _sun.transform.position = position;
    }

    public void Save(ref TimeSerialize timeSerialize)
    {
        var dataTime = new TimeSerialize
        {
            SunriseHour = _timeSettings.SunriseHour,
            SunsetHour = _timeSettings.SunsetHour,
            TimeMultiplier = _timeSettings.TimeMultiplier,
            CurrentDate = _timeService.CurrentTime.Date,
            StartHour = _timeService.CurrentTime.Hour,
            SunStayHour = _timeSettings.SunStayHour
        };

        timeSerialize = dataTime;
    }

    public void Load(TimeSerialize timeSerialize)
    {
        Setup(timeSerialize);
    }

    public void GetVolume()
    {
        RenderSettings.sun = _sun;
        var allVolumes = FindObjectsByType<Volume>();

        foreach (var vol in allVolumes)
        {
            if (vol.isGlobal)
            {
                _volume = vol;
                break;
            }
        }
        if (_volume != null)
            _volume.profile.TryGet(out _colorAdjustments);
    }

    public void ResetTimeScale()
    {
        TimeScale = 1f;
    }
}
