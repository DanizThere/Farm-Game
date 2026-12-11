using UnityEngine;

public class QuestsGUIOption : GUIOption
{
    private QuestView _questView;
    private ViewController _viewController;

    private void Start()
    {
        _viewController = ServiceLocator.Instance.GetService<ViewController>();
    }

    protected override void OnClick()
    {
        var prefab = _viewController.Get<QuestView>();
        var instance = Instantiate(prefab, _viewController.Canvas2D.transform);

        _questView = instance;

        _viewController.SetCurrentView(_questView);
    }
}
