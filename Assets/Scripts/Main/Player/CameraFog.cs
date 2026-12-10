using UnityEngine;

public class CameraFog : MonoBehaviour
{
    [SerializeField] private float _fogStartOffset = 80f;
    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = ServiceLocator.Instance.GetService<CameraHandler>().Camera;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;

        OnSetRenderDistance();
    }

    public void OnSetRenderDistance()
    {
        RenderSettings.fogEndDistance = _mainCamera.farClipPlane;
        RenderSettings.fogStartDistance = _mainCamera.farClipPlane - _fogStartOffset;
    }
}
