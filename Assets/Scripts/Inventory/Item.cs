using System;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "Item", menuName = "Items/Item")]
public class Item : ScriptableObject
{
    public string Id;
    public LocalizedString Name;
    public int MaxStack = 4;
    public float Weight = 10f;
    public GameObject Prefab;
    public Sprite Icon;
}
