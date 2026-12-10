public class PlayerEscapeHandler : SLMonoBehaviour
{
    private InputHandler _inputHandler;
    private ViewController _viewController;
    private PauseService _pauseService;

    protected override void SLStart()
    {
        base.SLStart();
        _inputHandler = ServiceLocator.Instance.GetService<InputHandler>();
        _viewController = ServiceLocator.Instance.GetService<ViewController>();
        _pauseService = ServiceLocator.Instance.GetService<PauseService>();

        _inputHandler.OnEscapeEvent += HandleEscape;
    }

    private void OnDestroy()
    {
        _inputHandler.OnEscapeEvent -= HandleEscape;
    }

    private void HandleEscape()
    {
        var view = _viewController.GetCurrentView();

        if (view == null)
        {
            _pauseService.Toggle(true);
            var prefab = _viewController.Get<PauseView>();
            var instance = Instantiate(prefab, _viewController.Canvas2D.transform);
            _viewController.SetCurrentView(instance);

            ServiceLocator.Instance.GetService<GameStateMachine>().SetState<UIGameState>();

            return;
        }

        if (view is PauseView)
        {
            _pauseService.Toggle(false);
        }
        _viewController.ClearCurrentView();
        ServiceLocator.Instance.GetService<GameStateMachine>().SetState<OuterWorldGameState>();
    }
}
