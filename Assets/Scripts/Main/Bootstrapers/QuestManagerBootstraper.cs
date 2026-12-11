using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public class QuestManagerBootstraper : Bootstraper
{
    [SerializeField] private QuestManager _prefab;
    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_prefab)) return;

        var instance = GameObject.Instantiate(_prefab, serviceLocator.transform);
        serviceLocator.Add(instance);
    }
}
