using UnityEngine;

public class Mirror : MonoBehaviour
{
    [Range(0, 2048)]
    [SerializeField] private int _textureSize = 512;
    [SerializeField] private string _mirrorLayerName = "Mirror";
    [SerializeField] private Renderer _mirrorRenderer;
    [SerializeField] private bool _isUp = false;

    private Camera _reflectionCamera;
    private RenderTexture _renderTexture;
    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = ServiceLocator.Instance.GetService<CameraHandler>().Camera;

        _renderTexture = new RenderTexture(_textureSize, _textureSize, 16)
        {
            name = $"Mirror_{gameObject.name}"
        };

        var cam = new GameObject($"Mirror_{gameObject.name}");
        cam.transform.SetParent(transform);
        cam.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        _reflectionCamera = cam.AddComponent<Camera>();

        _reflectionCamera.targetTexture = _renderTexture;
        _reflectionCamera.enabled = false;


        var mirrorLayer = LayerMask.NameToLayer(_mirrorLayerName);
        if (mirrorLayer != -1)
        {
            _reflectionCamera.cullingMask = ~(1 << mirrorLayer);
        }
        else
        {
            Debug.LogWarning($"Layer '{_mirrorLayerName}' not found.");
        }

        if (_mirrorRenderer.material.HasProperty("_BaseMap"))
        {
            _mirrorRenderer.material.mainTexture = _renderTexture;
        }
    }

    void OnBecameVisible()
    {
        if (_reflectionCamera != null) _reflectionCamera.enabled = true;
    }

    void OnBecameInvisible()
    {
        if (_reflectionCamera != null) _reflectionCamera.enabled = false;
    }

    void LateUpdate()
    {
        if (_reflectionCamera == null || !_reflectionCamera.enabled) return;

        //_reflectionCamera.fieldOfView = _mainCamera.fieldOfView;
        //_reflectionCamera.nearClipPlane = _mainCamera.nearClipPlane;
        //_reflectionCamera.farClipPlane = _mainCamera.farClipPlane;

        UpdateCameraTransform();

        //_reflectionCamera.Render();
    }

    void UpdateCameraTransform()
    {
        var mirrorTransform = transform;
        var mirrorNormal = mirrorTransform.forward;
        if (_isUp)
        {
            mirrorNormal = mirrorTransform.up;
        }

        var mainCamPos = _mainCamera.transform.position;
        var distanceToPlane = Vector3.Dot(mainCamPos - mirrorTransform.position, mirrorNormal);
        var reflectedPos = mainCamPos - 2f * distanceToPlane * mirrorNormal;

        var reflectedForward = Vector3.Reflect(_mainCamera.transform.forward, mirrorNormal);
        var reflectedUp = Vector3.Reflect(_mainCamera.transform.up, mirrorNormal);

        _reflectionCamera.transform.SetPositionAndRotation(reflectedPos, 
            Quaternion.LookRotation(reflectedForward, reflectedUp));
    }

    private void OnDestroy()
    {
        if (_reflectionCamera != null)
        {
            _reflectionCamera.targetTexture = null;
            Destroy(_reflectionCamera.gameObject);
        }
        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }
    }
}
