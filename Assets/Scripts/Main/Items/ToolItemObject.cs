using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ToolItemObject : ItemObject
{
    public Observable<GameObject> CurrentModel { get; private set; }
    [SerializeField] private GameObject[] _itemModels;
    [SerializeField] protected Animator _animator;
    private bool _isDurable;
    private float _durability;
    private float _maxDurability = 15;

    protected override void OnStart()
    {
        base.OnStart();
        CurrentModel = new(_itemModels[0]);
        if(_item is ToolItem tool)
        {
            _isDurable = tool.IsDurable;
            _maxDurability = tool.MaxDurability;
        }
        _durability = _maxDurability;
    }

    protected bool Raycast(out RaycastHit hitResult)
    {
        var result = Physics.Raycast(_cameraHandler.Position, _cameraHandler.GetDirection(), out var hit, _currentHand.HandDistance);
        hitResult = hit;
        return result;
    }

    public override void OnPickup(HandController handController)
    {
        base.OnPickup(handController);
        _animator?.SetTrigger("Show");
    }

    public override void HideItem(System.Action callback = null)
    {
        StartCoroutine(HideEnumerator(() => base.HideItem(callback)));
    }

    public override void OnThrow()
    {
        base.OnThrow();
        if (TryGetComponent<OutlineInteractor>(out var interactor))
        {
            interactor.Allow();
        }
    }

    public override void Use()
    {
        if (_isDurable)
        {
            _durability--;
            if(_durability <= 0)
            {
                _currentHand?.ClearItem();
            }
        }
    }

    public override void StopUse()
    {
        _animator?.SetBool("IsInteract", false);
    }

    private IEnumerator HideEnumerator(System.Action callback = null)
    {
        _animator.SetTrigger("Hide");
        var time = _animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(time);

        callback?.Invoke();
    }
}
