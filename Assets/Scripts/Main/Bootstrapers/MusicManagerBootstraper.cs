using System;
using UnityEngine;
using UnityEngine.InputSystem.XR;

[Serializable]
public class MusicManagerBootstraper : Bootstraper
{
    [SerializeField] private MusicManager _manager;
    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_manager)) return;

        var go = GameObject.Instantiate(_manager, serviceLocator.transform);
        serviceLocator.Add(go);
    }
}
