using UnityEngine;

public class InventoryGUIOption : GUIOption
{
    private InventoryController _inventory;

    private void Start()
    {
        _inventory = ServiceLocator.Instance.GetService<InventoryController>();
    }

    protected override void OnClick()
    {
        _inventory.Show();
    }
}
