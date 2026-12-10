using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneService : MonoBehaviour, IService
{
    [SerializeField] private List<string> _gameSceneNames = new();
    private Fading _fading;
    public string PreviousSceneName { get; private set; }

    private void Start()
    {
        GetFading();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void SetSceneName(string sceneName)
    {
        if (!_gameSceneNames.Contains(sceneName)) return;
        PreviousSceneName = sceneName;
    }

    public bool HasPreviousScene()
    {
        return !string.IsNullOrEmpty(PreviousSceneName) && _gameSceneNames.Contains(PreviousSceneName);
    }

    private void GetFading()
    {
        _fading = ServiceLocator.Instance.GetService<CameraHandler>().CameraHolder.Fading;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GetFading();
    }

    public void LoadSceneToGameplay()
    {
        if (string.IsNullOrEmpty(PreviousSceneName)) return;

        LoadScene(PreviousSceneName);
    }

    public void LoadScene(string sceneName)
    {
        PreviousSceneName = SceneManager.GetActiveScene().name;
        _fading.Fade(() =>
        {
            StartCoroutine(LoadSceneEnumerator(sceneName));
        });
    }

    private IEnumerator LoadSceneEnumerator(string sceneName)
    {
        yield return StartCoroutine(LoadSceneRoutine(SceneManager.LoadSceneAsync(sceneName)));
    }

    private IEnumerator LoadSceneRoutine(AsyncOperation operation)
    {
        if (operation == null)
        {
            Debug.LogError("Не удалось начать загрузку сцены.");
            yield break;
        }


        operation.allowSceneActivation = false;

        float timer = 0f;
        float targetProgress = 0f;
        float displayedProgress = 0f;

        while (operation.progress < 0.9f)
        {
            targetProgress = operation.progress / 0.9f;
            timer += Time.deltaTime;

            displayedProgress = Mathf.MoveTowards(
                displayedProgress,
                Mathf.Clamp01(targetProgress * 0.9f),
                Time.deltaTime * 2f
            );

            yield return null;
        }

        while (displayedProgress < 1f)
        {
            displayedProgress = Mathf.MoveTowards(displayedProgress, 1f, Time.deltaTime * 2f);
            yield return null;
        }

        operation.allowSceneActivation = true;

        while (!operation.isDone)
            yield return null;
    }
}
