using System;
using System.Collections;
using UnityEngine;

public class Bed : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioSource _audioSource;
    private CameraHandler _cameraHandler;
    private BedView _bedUI;
    private TimeManager _timeManager;

    private void Start()
    {
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>() ??
            throw new NullReferenceException($"{nameof(TimeManager)} doens't exist");
        _cameraHandler = ServiceLocator.Instance.GetService<CameraHandler>();
    }

    public void SkipHours(float hours)
    {
        StartCoroutine(Sleep(hours));

        Destroy(_bedUI.gameObject);
        _bedUI = null;
    }

    public DateTime GetPossibleTime(float hours)
    {
        return _timeManager.GetDate().AddHours(hours);
    }

    public void Show()
    {
        _audioSource.Play();
        var viewController = ServiceLocator.Instance.GetService<ViewController>();

        var prefab = viewController.Get<BedView>();
        var go = Instantiate(prefab, viewController.Canvas2D.transform);
        _bedUI = go;
        _bedUI.Setup(this);
        _bedUI.OnDestroyEvent += ServiceLocator.Instance.GetService<GameStateMachine>().SetState<OuterWorldGameState>;

        viewController.SetCurrentView(_bedUI);
    }

    private IEnumerator Sleep(float hours)
    {
        var expectedTime = _timeManager.CurrentTime.AddHours(hours);
        _timeManager.SpeedUp();

        while(_timeManager.CurrentTime < expectedTime)
        {
            yield return null;
        }

        _timeManager.ResetSpeed();
        yield return new WaitForSeconds(2f);

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<OuterWorldGameState>();
        _cameraHandler.CameraHolder.ResetTarget();
    }

    public void OnInteract()
    {
        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();
        Show();
    }

    public bool CanInteract()
    {
        return true;
    }
}
