using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseService : IService
{
    public bool OnPause => _isToggled;
    private List<IPauseable> _pausables = new();
    private bool _isToggled = false;

    public PauseService()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    ~PauseService()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _pausables = GameObject.FindObjectsByType<MonoBehaviour>().OfType<IPauseable>().ToList();
    }

    public void Add(IPauseable pausable)
    {
        if (_pausables.Contains(pausable)) return;
    }

    public void Toggle(bool toggle)
    {
        _isToggled = toggle;

        if (_isToggled)
        {
            SetTimeScale(0);
            return;
        }

        ResetTimeScale();
    }

    public void ResetTimeScale()
    {
        foreach(var pausable in _pausables)
        {
            pausable.ResetTimeScale();
        }
    }

    public void SetTimeScale(float timescale)
    {
        foreach (var pausable in _pausables)
        {
            pausable.SetTimeScale(timescale);
        }
    }
}
