using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ServiceLocator : MonoBehaviour
{
    public static ServiceLocator Instance;

    [SerializeField] private InputHandler _playerController;
    [SerializeField] private PlayerSettings _playerSettings;

    private Dictionary<Type, IService> _services = new();

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        DontDestroyOnLoad(Instance);

        ISaveService saveService = new JsonSaveService();

        Add(saveService);
        Add(_playerController);

        _playerController.Setup(_playerSettings);
    }

    public void Add(IService service)
    {
        if (_services.ContainsKey(service.GetType())) 
        { 
            return;
        }

        _services.Add(service.GetType(), service);
    }

    public bool ServiceExist(IService service)
    {
        return _services.ContainsKey(service.GetType());
    }

    public T GetService<T>()
    {
        if(!_services.TryGetValue(typeof(T), out var service))
        {
            throw new NullReferenceException($"{typeof(T).Name} doesn't exist");
        }

        return (T)service;
    }
}
