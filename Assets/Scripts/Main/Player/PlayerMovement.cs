using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.XR;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour, IPauseable
{
    public Transform Body => _body;
    public Transform Model => _model;

    public float TimeScale { get; set; } = 1f;

    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Transform _body;
    [SerializeField] private Transform _model;
    [SerializeField] private Animator _modelAnimator;

    [Space]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _footstepFrequency = 1f;
    [SerializeField] private AudioClip _footstepSound;
    [SerializeField] private AudioClip _jumpSound;
    [SerializeField] private AudioClip _landSound;

    [Space]
    [SerializeField] private float _gravityForce = 9.81f;
    [SerializeField] private float _jumpForce = 1.5f;
    private Vector3 _velocity;

    private float _moveSpeed;
    private float _runSpeed;

    private float _currentSpeed;
    private float _speed;
    private bool _isRunning;

    private InputHandler _controller;
   
    private float _speedScale = 1f;

    private List<HandController> _hands = new();
    private bool _moveBool = false;
    private float _footstepTimer = 0f;
    private bool _wasGrounded;

    private bool _isGrounded;
    private float _floatingTime;

    private PauseService _pauseService;


    public void Initialize(List<HandController> handControllers, PlayerData data)
    {
        _hands = handControllers;
        _controller = ServiceLocator.Instance.GetService<InputHandler>();

        _runSpeed = data.RunSpeed;
        _moveSpeed = data.MoveSpeed;
        _jumpForce = data.JumpForce;

        _speed = _currentSpeed = _moveSpeed;

        _pauseService = ServiceLocator.Instance.GetService<PauseService>();
        ServiceLocator.Instance.GetService<GameStateMachine>().GetState<OuterWorldGameState>().OnStartEvent += SetupEvents;

        ServiceLocator.Instance.GetService<GameStateMachine>().GetState<OuterWorldGameState>().OnExitEvent += OutputEvents;
    }

    private void SetupEvents()
    {
        _controller.OnJumpEvent += Jump;
        _controller.OnSprintEvent += OnRun;
        _controller.OnSprintReleasedEvent += OnWalk;
        _controller.OnSprintHoldedEvent += OnWalk;
    }

    private void OutputEvents()
    {
        _controller.OnJumpEvent -= Jump;
        _controller.OnSprintEvent -= OnRun;
        _controller.OnSprintReleasedEvent -= OnWalk;
        _controller.OnSprintHoldedEvent -= OnWalk;
    }

    private void Update()
    {
        if (_pauseService.OnPause) return;

        _isGrounded = Physics.Raycast(transform.position, Vector3.down, _characterController.height * .5f + .1f);
        if (_controller && _characterController.enabled)
            Move(_controller.Direction);

        if (_isGrounded)
            _speed = Mathf.Lerp(_speed, _currentSpeed, Time.deltaTime * 10f);
        else _speed = _moveSpeed;
        _currentSpeed = _isRunning ? _runSpeed : _moveSpeed;
        PlayFootstepSound();

        if (!_isGrounded) _floatingTime += Time.deltaTime;
        if (_isGrounded && !_wasGrounded)
        {
            if(_floatingTime > .5f)
            {
                _audioSource.PlayOneShot(_landSound);
                _floatingTime = 0f;
            }
        }

        _wasGrounded = _isGrounded;
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        var body = hit.collider.attachedRigidbody;

        if (body == null || body.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return;

        var pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.AddForce(pushDir * 2, ForceMode.Impulse);
    }

    private void PlayFootstepSound()
    {
        if (_footstepTimer >= _footstepFrequency)
        {
            _audioSource.PlayOneShot(_footstepSound);
            _footstepTimer = 0f;
            return;
        }

        if (_isGrounded && _characterController.velocity.magnitude > .1f)
        {
            _footstepTimer += Time.deltaTime * (1 + _currentSpeed / _runSpeed);
            return;
        }

        _footstepTimer = 0f;
    }

    private void FixedUpdate()
    {
        if (_pauseService.OnPause) return;

        if (_characterController.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -2f;
        }

        _velocity.y += _gravityForce * -1 * TimeScale * Time.fixedDeltaTime;

        if(_characterController.enabled)
            _characterController.Move(_velocity);
    }

    private void OnDestroy()
    {
        _controller.OnJumpEvent -= Jump;
        _controller.OnSprintEvent -= OnRun;
        _controller.OnSprintReleasedEvent -= OnWalk;
        _controller.OnSprintHoldedEvent -= OnWalk;

        ServiceLocator.Instance.GetService<GameStateMachine>().GetState<OuterWorldGameState>().OnStartEvent -= SetupEvents;

        ServiceLocator.Instance.GetService<GameStateMachine>().GetState<OuterWorldGameState>().OnExitEvent -= OutputEvents;
    }

    private void OnRun()
    {
        _isRunning = true;
        foreach(var hand in _hands)
        {
            hand.GetComponentInChildren<ItemBobbing>().isRunning = _isRunning;
        }
    }
    private void OnWalk()
    {
        _isRunning = false;
        foreach (var hand in _hands)
        {
            hand.GetComponentInChildren<ItemBobbing>().isRunning = _isRunning;
        }
    }

    public void SetTimeScale(float timeScale)
    {
        TimeScale = timeScale;
    }

    public void SetPosition(Vector3 position)
    {
        _characterController.enabled = false;
        transform.position = position;
        _characterController.enabled = true;
    }

    public void Move(Vector3 move)
    {
        var anyHold = _hands.Where(x => x.IsTotalBusy).ToList();

        var direction = _body.forward * move.z + _body.right * move.x;
        var delta = _currentSpeed * Time.deltaTime * direction * _speedScale;
        var newPosition = _body.position + delta;

        _moveBool = _characterController.velocity.magnitude > .1f;
        if (_modelAnimator != null)
        {
            _modelAnimator.SetBool("Move", _moveBool);
        }
        foreach (var hand in _hands)
        {
            hand.GetComponentInChildren<ItemBobbing>().EnableBobbing = _moveBool;
        }

        if (anyHold.Any())
        {
            var hand = anyHold[0];
            var offset = newPosition - hand.transform.position;

            if (offset.sqrMagnitude > hand.HandDistance * hand.HandDistance)
            {
                newPosition = hand.transform.position + offset.normalized * hand.HandDistance;
            }
            //else
            //{
            //    newPosition = Vector3.Lerp(newPosition, hand.transform.position, Time.deltaTime * _timeScale * .5f);
            //}
        }

        _characterController.Move(newPosition - _body.position);
    }

    private void Jump()
    {
        if (_characterController.isGrounded)
        {
            _velocity.y = Mathf.Sqrt(_jumpForce * -1f * -_gravityForce * TimeScale);
            if (_modelAnimator != null)
            {
                _modelAnimator.SetTrigger("Jump");
            }
            _audioSource.PlayOneShot(_jumpSound);
        }
    }

    public void SetSpeedScale(float obj)
    {
        _speedScale = obj;
    }

    public void ResetTimeScale()
    {
        TimeScale = 1f;
    }
}
