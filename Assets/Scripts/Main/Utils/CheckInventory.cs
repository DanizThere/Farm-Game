using System;
using System.Linq;
using UnityEngine;

public class CheckInventory
{
    private readonly Inventory _playerInventory;

    public CheckInventory()
    {
        _playerInventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
    }

    public bool ItemExists(Item item, int count = 1)
    {
        if(_playerInventory == null)
        {
            throw new NullReferenceException("Player Inventory is null");
        }

        return _playerInventory.GetItemsCount(item.Id) >= count;
    }
}
