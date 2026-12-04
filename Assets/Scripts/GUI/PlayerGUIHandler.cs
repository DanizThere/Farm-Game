using UnityEngine;

public class PlayerGUIHandler : SLMonoBehaviour
{
    private PlayerGUI _gui;
    private PauseService _pauseService;
    private InputHandler _inputHandler;

    protected override void SLStart()
    {
        base.SLStart();

        _pauseService = ServiceLocator.Instance.GetService<PauseService>();
        _inputHandler = ServiceLocator.Instance.GetService<InputHandler>();

        _inputHandler.OnWatchEvent += ShowTime;
        _inputHandler.OnWatchReleasedEvent += HideTime;

        var viewController = ServiceLocator.Instance.GetService<ViewController>();
        var go = Instantiate(viewController.Get<PlayerGUI>(), viewController.Canvas2D.transform);
        _gui = go;

    }

    public void ShowTime()
    {
        if (_pauseService.OnPause) return;

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();
    }

    public void HideTime()
    {
        if (_pauseService.OnPause) return;

        var currentView = ServiceLocator.Instance.GetService<ViewController>().GetCurrentView();

        if(currentView == null || currentView == _gui)
            ServiceLocator.Instance.GetService<GameStateMachine>().SetState<OuterWorldGameState>();
    }
}
