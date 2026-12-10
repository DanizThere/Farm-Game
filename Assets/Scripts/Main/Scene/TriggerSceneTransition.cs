using UnityEngine;

public class TriggerSceneTransition : MonoBehaviour
{
    public bool IsAllowed = true;
    [SerializeField] private string _sceneName;
    private bool _isTriggered = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!IsAllowed) return;
        if (_isTriggered) return;

        _isTriggered = true;
        ServiceLocator.Instance.GetService<SceneService>().LoadScene(_sceneName);
    }
}
