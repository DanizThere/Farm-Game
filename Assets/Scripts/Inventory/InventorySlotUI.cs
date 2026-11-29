using Assets.Scripts.Extenisions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventorySlotUI : View, ISelectable, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public Inventory InventorySource => _inventory;
    public int SlotIndex => _slotIndex;
    [SerializeField] private Image iconImage;
    [SerializeField] private CanvasGroup _canvasGroup;
    private RectTransform _imageRect;
    private RectTransform _container;

    private Inventory _inventory;
    private int _slotIndex;

    private Color _originalColor;

    public virtual void Initialize(Inventory inventory, int index, RectTransform container)
    {
        _inventory = inventory;
        _slotIndex = index;
        _originalColor = iconImage.color;
        _imageRect = iconImage.GetComponent<RectTransform>();
        _container = container;

        UpdateSlot();
    }

    public void UpdateSlot()
    {
        var slot = _inventory.GetSlot(_slotIndex);

        var local = VectorExtension.NormalizedPointToScreen(_container, slot.Position, null);
        var rect = transform as RectTransform;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _container, local,
            null, out var localPointer))
        {
            rect.anchoredPosition = localPointer;
        }
        //rect.anchoredPosition = local;


        if (slot.IsEmpty)
        {
            iconImage.sprite = null;
            iconImage.color = _originalColor;
        }
        else
        {
            iconImage.sprite = slot.Item.Icon;
            iconImage.color = Color.white;
        }
    }

    public InventorySlot GetSlotByIndex()
    {
        return _inventory.GetSlot(_slotIndex);
    }

    public override void Show()
    {
        var slot = GetSlotByIndex();
        if (slot.IsEmpty) return;
    }

    public override void Hide()
    {
    }

    public bool CanSelect()
    {
        return true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = .6f;
        _canvasGroup.blocksRaycasts = false;
        var rect = transform as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _container, eventData.position,
            eventData.pressEventCamera, out var localPointer))
        {
            rect.anchoredPosition = localPointer;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        var rect = transform as RectTransform;

        rect.anchoredPosition = eventData.position;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _container, eventData.position,
            eventData.pressEventCamera, out var localPointer))
        {
            rect.anchoredPosition = localPointer;
        }
    }

    public Vector2 ScreenToLocal(RectTransform rect, Vector2 screenPoint, Camera cam)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            rect, screenPoint, cam, out var local);
        return local;
    }
}
