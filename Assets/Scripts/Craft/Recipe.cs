using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Recipe", menuName = "Recipe")]
public class Recipe : ScriptableObject
{
    public string Id = Guid.NewGuid().ToString();
    public List<RecipePart> Parts = new();
    public Item Result;
    public int ResultCount = 1;

    public bool IsAllowed(List<RecipePart> parts)
    {
        foreach (var required in Parts)
        {
            float available = parts
                .Where(p => p.Item == required.Item)
                .Sum(p => p.Count);

            if (available < required.Count)
                return false;
        }
        return true;
    }
}

[Serializable]
public class RecipePart
{
    public Item Item;
    public float Count;
}