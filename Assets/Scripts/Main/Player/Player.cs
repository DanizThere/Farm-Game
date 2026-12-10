using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private string _id = Guid.NewGuid().ToString();
    [SerializeField] private AnimationCurve _saturateCurve;

    private PlayerService _playerService;
    private TimeManager _timeManager;

    private void Start()
    {
        _playerService = ServiceLocator.Instance.GetService<PlayerService>();
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();

        _timeManager.OnChangeStage += _playerService.Eval;
    }

    private void OnDestroy()
    {
        _timeManager.OnChangeStage -= _playerService.Eval;
    }

    public void AppendMoney(float value, bool force = false)
    {
        _playerService.AppendMoney(value, force);
    }

    public void Eat(float saturation, string foodType)
    {
        _playerService.Eat(saturation, foodType, _saturateCurve);
    }
}
