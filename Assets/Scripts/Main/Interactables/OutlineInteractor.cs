using System.Linq;
using UnityEngine;

public class OutlineInteractor : MonoBehaviour
{
    [SerializeField] private Renderer[] _renderer;
    private Material[] _outline;
    private Color _defaultColor;
    private Color _interactColor = Color.white;
    private float _defaultOutline;
    private bool _allowShow = true;

    private void Awake()
    {
        if (!_renderer.Any())
        {
            _renderer = GetComponentsInChildren<Renderer>();
        }

        var requiredShader = Shader.Find("Shader Graphs/Outline");

        var materials = _renderer.SelectMany(x => x.materials).Where(x => x != null && x.shader == requiredShader);
        _outline = materials.ToArray();

        if (_outline.Any())
        {
            foreach(var  material in _outline)
            {
                _defaultColor = material.GetColor("_Color");
                _defaultOutline = material.GetFloat("_Outline");
            }  
        }
    }
    public void Allow()
    {
        _allowShow = true;
    }

    public void Deny()
    {
        _allowShow = false;
        SetOutline(_defaultColor, 0f);
    }

    public void Show()
    {
        if (_outline == null || !_allowShow) return;
        SetOutline(_interactColor, _defaultOutline);
    }

    public void Hide()
    {
        if (_outline == null) return;
        SetOutline(_defaultColor, _defaultOutline);
    }

    private void SetOutline(Color color, float outline)
    {
        if (!_outline.Any()) return;

        foreach (var material in _outline)
        {
            material.SetColor("_Color", color);
            material.SetFloat("_Outline", outline);
        }
    }
}
