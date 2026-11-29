using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RecipeService : IService
{
    private List<Recipe> _recipes = new();

    private HashSet<string> _unlockedRecipesIds = new();

    public List<Recipe> GetUnlockedRecipes()
    {
        return _recipes.Where(x => _unlockedRecipesIds.Any(y => y == x.Id)).ToList();
    }

    public RecipeService(List<Recipe> recipes)
    {
        _recipes = recipes;
    }

    public void AddUnlocked(List<string> ids)
    {
        foreach(var id in ids)
        {
            _unlockedRecipesIds.Add(id);
        }
    }
}
