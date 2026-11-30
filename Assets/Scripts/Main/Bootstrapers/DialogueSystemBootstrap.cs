using System;
using UnityEngine;

[Serializable]
public class DialogueSystemBootstrap : Bootstraper
{
    [SerializeField] private DialogueSystem _prefab;
    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_prefab)) return;

        var go = GameObject.Instantiate(_prefab, serviceLocator.transform);
        serviceLocator.Add(go);
    }
}
