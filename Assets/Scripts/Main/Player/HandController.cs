using System;
using UnityEngine;

[RequireComponent(typeof(InUpdateFollower))]
public class HandController : MonoBehaviour
{
    public Action OnPickup = delegate { };
    public Action OnHide = delegate { };
    public Action OnThrow = delegate { };

    public Vector3 DefaultModelPosition {  get; private set; }
    public Transform ModelTransform => _modelTransform;
    public Quaternion DefaultRotation => _defaultRotation;
    public bool IsBusy => _currentItemObject;
    public bool IsEffortOrObjectBusy => _currentObject;
    public bool IsTotalBusy => _currentItemObject || _currentObject;
    public float HandDistance => _handDistance;

    public Hand CurrentHandType => _currentHand;

    [SerializeField] private Hand _currentHand;
    [Range(.1f, 1f)]
    [SerializeField] private float _handForce = .3f;
    [SerializeField] private float _handDistance = 5f;
    [SerializeField] private Transform _modelTransform;
    [SerializeField] private Transform _slotTransform;
    [Space]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _pickupSound;
    [SerializeField] private AudioClip _swingSound;
    [SerializeField] private AudioClip _hideSound;
    private InUpdateFollower _inUpdateFollower;

    private CameraHandler _handler;
    private PhysicObject _currentObject;
    private Player _player;

    private ItemObject _currentItemObject;

    private Transform _defaultTarget;
    private Transform _currentTarget;

    private Quaternion _defaultRotation;

    private void FixedUpdate()
    {
        _currentObject?.Move();
    }

    private void OnDestroy()
    {
        var inputHandler = ServiceLocator.Instance.GetService<InputHandler>();
        var gameState = ServiceLocator.Instance.GetService<GameStateMachine>();


        if (inputHandler != null)
        {
            if (_currentHand == Hand.Left)
            {
                inputHandler.OnClickEvent -= OnClick;
                inputHandler.OnClickHoldedEvent -= OnHold;
                inputHandler.OnClickReleased -= OnRelease;
            }
            else
            {
                inputHandler.OnRightClickEvent -= OnClick;
                inputHandler.OnRightClickHoldedEvent -= OnHold;
                inputHandler.OnRightClickReleased -= OnRelease;
            }
        }

        gameState.GetState<OuterWorldGameState>().OnUpdateEvent -= OuterUpdate;
        gameState.GetState<OuterWorldGameState>().OnStartEvent -= SetupOuter;
        gameState.GetState<OuterWorldGameState>().OnExitEvent -= DisposeOuter;

    }

    public enum Hand
    {
        Left = 0,
        Right = 1
    }

    public void Initialize(Transform target, CameraHandler handler, Player player)
    {
        _player = player;
        _defaultRotation = transform.rotation;
        DefaultModelPosition = _modelTransform.position;

        _handler = handler;

        _defaultTarget = target;

        _inUpdateFollower = GetComponent<InUpdateFollower>();
        _inUpdateFollower.SetTarget(_defaultTarget);

        var gameState = ServiceLocator.Instance.GetService<GameStateMachine>();

        gameState.GetState<OuterWorldGameState>().OnUpdateEvent += OuterUpdate;
        gameState.GetState<OuterWorldGameState>().OnStartEvent += SetupOuter;
        gameState.GetState<OuterWorldGameState>().OnExitEvent += DisposeOuter;
    }

    public bool CurrentObjectIsThat(PhysicObject obj)
    {
        return obj == _currentObject;
    }


    public void PickupItem(ItemObject item, bool fromWorld = true)
    {
        if (item == null) return;

        if (fromWorld)
            _currentItemObject = item;
        else
            _currentItemObject = Instantiate(item);

        _currentItemObject.OnPickup(this);
        _currentItemObject.gameObject.SetActive(true);
        _currentItemObject.transform.SetParent(_slotTransform);
        _currentItemObject.SetPositionAndRotation(0);
        
        //TODO: add instanceId to slot;
        if(fromWorld) GetComponent<HandSlot>().SetItem(_currentItemObject.Item, item.InstanceId);
        else
        {
            _audioSource.PlayOneShot(_hideSound);
            OnPickup?.Invoke();
        }


    }

    public void ClearItem()
    {
        _audioSource.PlayOneShot(_hideSound);
        GetComponent<HandSlot>().ClearItem();
        OnHide?.Invoke();
    }

    public void DeleteItem()
    {
        if (_currentItemObject)
        {
            _currentItemObject.HideItem(() =>
            {
                Destroy(_currentItemObject.gameObject);
                _currentItemObject = null;
            });
            return;
        }

        _currentItemObject = null;
    }

    public void SetTarget(Transform target)
    {
        _currentTarget = target;
        _inUpdateFollower.SetTarget(_currentTarget);
    }

    public void ResetTarget()
    {
        _inUpdateFollower.SetTarget(_defaultTarget);
    }
    private void OuterUpdate()
    {
    }

    private void SetupOuter()
    {
        var inputHandler = ServiceLocator.Instance.GetService<InputHandler>();

        if (_currentHand == Hand.Left)
        {
            inputHandler.OnClickEvent += OnClick;
            inputHandler.OnClickHoldedEvent += OnHold;
            inputHandler.OnClickReleased += OnRelease;
        }
        else
        {
            inputHandler.OnRightClickEvent += OnClick;
            inputHandler.OnRightClickHoldedEvent += OnHold;
            inputHandler.OnRightClickReleased += OnRelease;
        }
    }

    private void DisposeOuter()
    {
        var inputHandler = ServiceLocator.Instance.GetService<InputHandler>();

        if (_currentHand == Hand.Left)
        {
            inputHandler.OnClickEvent -= OnClick;
            inputHandler.OnClickHoldedEvent -= OnHold;
            inputHandler.OnClickReleased -= OnRelease;
        }
        else
        {
            inputHandler.OnRightClickEvent -= OnClick;
            inputHandler.OnRightClickHoldedEvent -= OnHold;
            inputHandler.OnRightClickReleased -= OnRelease;
        }
    }

    private void OnClick()
    {
        var raycast = Physics.Raycast(_handler.Position, _handler.GetDirection(), out var hit, _handDistance);

        if (_currentItemObject)
        {
            _currentItemObject.Use();
            return;
        }

        if (raycast)
        {
            if (TryGetNPC(hit)) return;
            if (TryGetItemObject(hit)) return;
            if (TryGetPhysicObject(hit)) return;

            TryInteract(hit);
        }
    }

    private void TryInteract(RaycastHit hit)
    {
        IInteractable interactable;
        if (hit.transform.TryGetComponent<IInteractable>(out interactable))
        {

            if (interactable.CanInteract())
            {
                interactable.OnInteract();
                return;
            }

            //note to unactive object
        }

        if (!hit.transform.TryGetComponent<IInteractable>(out _))
        {
            interactable = hit.transform.GetComponentInParent<IInteractable>();
            if(interactable == null) return;
            if (interactable.CanInteract())
            {
                interactable.OnInteract();
                return;
            }
        }
    }

    private void OnHold()
    {
        if (_currentItemObject)
        {
            _currentItemObject?.StopUse();
            return;
        }

        if (_currentObject)
        {
            _currentObject.UnGrab(this);
            _currentObject = null;

            _inUpdateFollower.enabled = true;

            return;
        }
    }

    private void OnRelease()
    {
        OnHold();
    }

    private bool TryGetNPC(RaycastHit hit)
    {
        if (hit.transform.TryGetComponent<NPC>(out var npc))
        {
            npc.StartDialogue(_player.transform.position);
            return true;
        }

        npc = hit.transform.GetComponentInParent<NPC>();

        if (npc != null)
        {
            npc.StartDialogue(_player.transform.position);
            return true;
        }

        return false;
    }

    private bool TryGetItemObject(RaycastHit hit)
    {
        if (hit.transform.TryGetComponent<ItemObject>(out var itemObject))
        {
            if (itemObject.IsHolded) return false;

            _audioSource.PlayOneShot(_pickupSound);

            PickupItem(itemObject);
            return true;
        }

        return false;
    }

    private bool TryGetPhysicObject(RaycastHit hit)
    {
        var isGrabbing = hit.transform.TryGetComponent<PhysicObject>(out _currentObject);

        if (_currentObject != null)
        {
            _currentObject.Grab(_handForce, _handler, this);
        }
        else
        {
            _inUpdateFollower.enabled = true;
        }

        return isGrabbing;
    }

    public void Eat(float saturation, string foodType)
    {
        _player.Eat(saturation, foodType);
    }
}
