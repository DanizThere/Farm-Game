using TMPro;
using UnityEngine;
using UnityEngine.Localization;

[RequireComponent(typeof(BoxCollider))]
public class TutorialBoxMessage : SLMonoBehaviour
{
    private TutorialBoxView _tutorialBoxUI;
    [SerializeField] private LocalizedString _message;
    private ViewController _viewController;

    protected override void SLStart()
    {
        base.SLStart();

        _viewController = ServiceLocator.Instance.GetService<ViewController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<PlayerController>(out _))
        {
            var go = Instantiate(_viewController.Get<TutorialBoxView>(), _viewController.Canvas2D.transform);
            _tutorialBoxUI = go;

            var translated = _message.GetLocalizedStringSafe();
            _tutorialBoxUI.Setup(translated);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out _))
        {
            Destroy(_tutorialBoxUI.gameObject);
            _tutorialBoxUI = null;
        }
    }
}
