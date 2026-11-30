using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SceneData : MonoBehaviour
{
    [SerializeField] private List<SceneTransition> _sceneTransitions = new();

    public Vector3 GetTransitionPoint(string sceneName)
    {
        return _sceneTransitions.FirstOrDefault(x => x.SceneName == sceneName).TransitionPoint.position;
    }
}
