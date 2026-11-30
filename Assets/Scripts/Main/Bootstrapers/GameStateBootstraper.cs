using System.Collections;
using UnityEngine;

[System.Serializable]
public class GameStateBootstraper : Bootstraper
{
    [SerializeField] private GameStateMachine _gameState;

    public override void Inject(ServiceLocator serviceLocator)
    {
        if (serviceLocator.ServiceExist(_gameState)) return;

        var go = GameObject.Instantiate(_gameState, serviceLocator.transform);
        serviceLocator.Add(go);
    }
}
