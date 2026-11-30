using UnityEngine;

public class InteractSceneTransition : MonoBehaviour, IInteractable
{
    [SerializeField] private string _sceneName;
    public bool CanInteract()
    {
        return true;
    }

    public void OnInteract()
    {
        var inputHandler = FindAnyObjectByType<InputHandler>();
        inputHandler.ClearAllSubscribers();
        ServiceLocator.Instance.GetService<SceneService>().LoadScene(_sceneName);
    }
}
