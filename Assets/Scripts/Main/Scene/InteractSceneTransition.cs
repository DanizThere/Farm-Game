using UnityEngine;

public class InteractSceneTransition : MonoBehaviour, IInteractable
{
    [SerializeField] private string _sceneName;
    private bool _isTriggered = false;

    public bool CanInteract()
    {
        return !_isTriggered;
    }

    public void OnInteract()
    {
        _isTriggered = true;
        var inputHandler = FindAnyObjectByType<InputHandler>();
        inputHandler.ClearAllSubscribers();
        ServiceLocator.Instance.GetService<SceneService>().LoadScene(_sceneName);
    }
}
