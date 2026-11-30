using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RecipeServiceBootstrap : Bootstraper
{
    [SerializeField] private List<Recipe> _recipes = new();
    public override void Inject(ServiceLocator serviceLocator)
    {
        var service = new RecipeService(_recipes);
        if (serviceLocator.ServiceExist(service)) return;

        ServiceLocator.Instance.Add(service);
    }
}
