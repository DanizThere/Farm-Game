using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Initial Save Data", menuName = "Initial Save Data")]
public class InitData : ScriptableObject
{
    public List<InventoryStart> Inventory = new();
    public TimeSettings Time;
    public List<SaveObject> Objects = new();
    public List<DialogueNodeGroup> Dialogues = new();
    public PlayerData Player = new();
    public string StartSceneName;
    public Vector3 PlayerStartPosition;
    public List<Recipe> UnlockedRecipes = new();
}