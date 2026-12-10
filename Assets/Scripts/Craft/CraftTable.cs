using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CraftTable : MonoBehaviour, IInteractable
{
    public int Count => _recipes.Count;
    [SerializeField] private List<Recipe> _recipes = new();
    private List<Recipe> _allowedRecipes = new();

    private Inventory _inventory;
    private List<RecipePart> _existingParts = new();

    private void Start()
    {
        _inventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
        _recipes = ServiceLocator.Instance.GetService<RecipeService>().GetUnlockedRecipes();
    }

    public void SetupRecipes()
    {
        if (_inventory == null || !_recipes.Any())
        {
            print("inventory/recipes is null");
            return;
        }

        var groups = _inventory.GetSlots().GroupBy(x => x.Item).ToDictionary(x => x.Key, x => x.Count());
        _existingParts = groups.Select(x => new RecipePart
        {
            Item = x.Key,
            Count = x.Value
        }).ToList();

        _allowedRecipes = _recipes.Where(x => x.IsAllowed(_existingParts)).ToList();
    }

    public Recipe GetRecipe(int index)
    {
        if (index < 0 || index >= _recipes.Count) return null;

        return _recipes[index];
    }

    public bool Craft(int index)
    {
        var slots = _inventory.GetSlots();
        if (!IsAllowedCraft(index)) return false;

        foreach (var part in _existingParts)
        {
            for (int i = 0; i < part.Count; i++)
            {
                var item = slots.FirstOrDefault(x => x.Item == part.Item);
                var indexOf = slots.IndexOf(item);
                _inventory.RemoveItem(indexOf);
            }
        }

        var result = _recipes[index];
        for(int i = 0; i <= result.ResultCount; i++)
        {
            _inventory.AddItem(result.Result, Random.insideUnitCircle, Guid.NewGuid().ToString());
        }
        return true;
    }

    public bool IsAllowedCraft(int index)
    {
        if (index < 0 || index >= _recipes.Count) return false;

        var recipe = _recipes[index];
        return _allowedRecipes.Contains(recipe);
    }

    public void OnInteract()
    {
        SetupRecipes();

        var viewController = ServiceLocator.Instance.GetService<ViewController>();
        var ui = viewController.Get<CraftTableView>();

        var instance = Instantiate(ui, viewController.Canvas2D.transform);
        instance.Construct(this);

        viewController.SetCurrentView(instance);

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();
    }

    //crafttable should be always interactivable
    public bool CanInteract()
    {
        return true;
    }
}
