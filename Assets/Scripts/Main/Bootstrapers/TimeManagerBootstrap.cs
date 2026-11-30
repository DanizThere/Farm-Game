using System.Collections;
using UnityEngine;

[System.Serializable]
public class TimeManagerBootstrap : Bootstraper
{
    [SerializeField] private TimeManager _timeManager;
    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_timeManager)) return;

        var go = GameObject.Instantiate(_timeManager, serviceLocator.transform);
        serviceLocator.Add(go);
    }
}