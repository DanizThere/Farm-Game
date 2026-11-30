using System;
using UnityEngine;

public class DayStageSwitcher : MonoBehaviour, IInteractable
{
    public Action OnSwitch = delegate { };
    [SerializeField] private DayStage _requiredStage;
    private TimeManager _timeManager;

    private void Start()
    {
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
    }


    public bool CanInteract()
    {
        return _timeManager.CurrentStage == _requiredStage;
    }

    public void OnInteract()
    {
        _timeManager.EnableTick();
        OnSwitch?.Invoke();
    }
}
