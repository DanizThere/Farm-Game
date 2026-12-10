using System;
using UnityEngine;

[Serializable]
public class InventoryStart
{
    public Item Item;
    public Vector2 Position;
    public float Durability;
    public string Id = Guid.NewGuid().ToString();
}