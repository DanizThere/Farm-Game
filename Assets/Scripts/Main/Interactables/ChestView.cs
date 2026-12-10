using Assets.Scripts.Extenisions;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChestView : View, IDropHandler
{
    public event Action OnClose;
    [SerializeField] private GameObject _panel;
    private List<InventorySlotView> _slotsUI = new();
    private Inventory _inventory;


    private void Awake()
    {
        _isActive.ValueChanged += _panel.SetActive;
    }

    private void OnDestroy()
    {
        OnClose?.Invoke();
    }

    public override void Hide()
    {
        base.Hide();
        OnClose?.Invoke();

        foreach(var slot in _slotsUI)
        {
            Destroy(slot.gameObject);
        }

        _slotsUI.Clear();
    }

    public override void Show()
    {
        base.Show();

        var invSlotUI = ServiceLocator.Instance.GetService<ViewController>().Get<InventorySlotView>();

        for (int i = 0; i < _inventory.SlotsCount; i++)
        {
            var slot = Instantiate(invSlotUI, _panel.transform);
            slot.Initialize(_inventory, i, _panel.transform as RectTransform);
            _slotsUI.Add(slot);

            slot.UpdateSlot();
        }
    }

    public InventorySlot GetSlot(int index)
    {
        return _inventory.GetSlot(index);
    }

    public void Init(Inventory inventory)
    {
        _inventory = inventory;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag.TryGetComponent<InventorySlotView>(out var ui))
        {
            var normalized = VectorExtension.GetNormalizedPointInRect(_panel.transform as RectTransform, eventData.position, eventData.pressEventCamera, out var normalizedVector);

            var slotItem = ui.GetSlotByIndex();
            if (slotItem == null) return;

            //var point = ui.ScreenToLocal(_panel.transform as RectTransform, eventData.position, eventData.pressEventCamera);

            if (eventData.pointerDrag.TryGetComponent<HandSlotView>(out var slot))
            {
                var slotHandItem = slot.GetSlot();
                if (slotItem == null) return;
                if (_inventory.AddItem(slotHandItem.Item, normalizedVector, slotHandItem.InstanceId))
                    slot.ClearItem();
            }
            if (ui.InventorySource != _inventory)
            {
                _inventory.AddItem(slotItem.Item, normalizedVector, slotItem.InstanceId);
                ui.InventorySource.RemoveItem(ui.SlotIndex);
            }
            else
            {
                slotItem.SetPosition(normalizedVector);
            }

            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        foreach (var slot in _slotsUI)
        {
            Destroy(slot.gameObject);
        }

        _slotsUI.Clear();
        var invSlotUI = ServiceLocator.Instance.GetService<ViewController>().Get<InventorySlotView>();

        for (int i = 0; i < _inventory.SlotsCount; i++)
        {
            var slot = Instantiate(invSlotUI, _panel.transform);
            slot.Initialize(_inventory, i, _panel.transform as RectTransform);
            _slotsUI.Add(slot);

            slot.UpdateSlot();
        }
    }
}