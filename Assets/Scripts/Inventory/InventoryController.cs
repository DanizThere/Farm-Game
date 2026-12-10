using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryController : SLMonoBehaviour, IService
{
    public Inventory Inventory => _inventory;
    [SerializeField] private Inventory _inventory;
    private List<HandSlot> _slots = new();
    private InventoryView _inventoryUI;

    private GameStateMachine _gameStateMachine;
    private ViewController _viewController;

    protected override void SLStart()
    {
        _gameStateMachine = ServiceLocator.Instance.GetService<GameStateMachine>() ??
            throw new System.NullReferenceException($"{nameof(GameStateMachine)} doens't exist");
        _viewController = ServiceLocator.Instance.GetService<ViewController>() ??
            throw new System.NullReferenceException($"{nameof(ViewController)} doens't exist");

        _gameStateMachine.GetState<InventoryGameState>().OnExitEvent += HideUI;
        _gameStateMachine.GetState<InventoryGameState>().OnStartEvent += ShowUI;
    }

    public void ClearOldHandSlots()
    {
        _slots.Clear();
    }

    public void OpenChest(ChestView chestUI, InventoryView inventoryUI)
    {
        _viewController.SetCurrentView(chestUI);

        chestUI.Show();
        inventoryUI.Setup(_inventory, _slots);
        inventoryUI.Show();

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();
    }

    public void AddSlot(HandSlot slot)
    {
        if (!_slots.Contains(slot))
        {
            _slots.Add(slot);
        }
    }

    public void Show()
    {
        _gameStateMachine.SetState<InventoryGameState>();
    }

    public void Hide()
    {
        _gameStateMachine.SetState<OuterWorldGameState>();
    }

    private void ShowUI()
    {
        _inventoryUI = Instantiate(_viewController.Get<InventoryView>(), _viewController.Canvas2D.transform);
        _viewController.SetCurrentView(_inventoryUI);
        _inventoryUI.Setup(_inventory, _slots);
    }

    private void HideUI()
    {
        Destroy(_inventoryUI.gameObject);
        _inventoryUI = null;
    }
}
