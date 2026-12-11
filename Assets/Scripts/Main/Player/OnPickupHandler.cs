using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class OnPickupHandler : MonoBehaviour
{
    private HandController _handController;
    private Inventory _inventory;
    private QuestManager _questManager;
    private void Start()
    {
        _inventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
        _questManager = ServiceLocator.Instance.GetService<QuestManager>();
        _handController.OnPickup += Check;
    }

    private void OnDestroy()
    {
        _handController.OnPickup -= Check;
    }

    private void Check()
    {
        
    }
}
