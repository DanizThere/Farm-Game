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
    }

    public void ShowTime()
    {
        if (_pauseService.OnPause) return;

        var viewController = ServiceLocator.Instance.GetService<ViewController>();
        var go = Instantiate(viewController.Get<PlayerGUI>(), viewController.Canvas2D.transform);

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();

        _gui = go;
    }

    public void HideTime()
    {
        if (_pauseService.OnPause) return;

        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<OuterWorldGameState>();

        Destroy(_gui.gameObject);
    }
}
