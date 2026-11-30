using System;
using UnityEngine;

[Serializable]
public class SceneServiceBootstraper : Bootstraper
{
    [SerializeField] private SceneService _sceneService;
    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_sceneService)) return;

        var go = GameObject.Instantiate(_sceneService, serviceLocator.transform);
        serviceLocator.Add(go);
    }
}
