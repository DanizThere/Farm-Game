using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OutlineInteractor : MonoBehaviour
{
    [SerializeField] private Renderer[] _selectedRenderers;
    [SerializeField] private Color _defaultColor = Color.black;
    [SerializeField] private Color _interactColor = Color.white;
    [SerializeField] private float _defaultOutline = 1.02f;
    private bool _allowShow = true;

    private List<CustomMaterial> _materials = new();
    private bool _canShow = false;

    private void Awake()
    {
        var requiredShader = Shader.Find("Shader Graphs/Outline");

        var materials = new List<CustomMaterial>();

        foreach(var renderer in _selectedRenderers)
        {
            var requiredMaterial = renderer.materials.FirstOrDefault(x => x.shader == requiredShader);
            if (requiredMaterial == null) continue;

            var newMaterial = new CustomMaterial(renderer, requiredMaterial);
            materials.Add(newMaterial);
        }

        _materials = materials;
        _canShow = true;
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
        if (!_materials.Any() || !_allowShow) return;
        SetOutline(_interactColor, _defaultOutline);
    }

    public void Hide()
    {
        if (!_materials.Any()) return;
        SetOutline(_defaultColor, _defaultOutline);
    }

    private void SetOutline(Color color, float outline)
    {
        if (!_canShow) return;
        if (!_materials.Any()) return;

        foreach (var material in _materials)
        {
            material.MaterialPropertyBlock.SetColor("_Color", color);
            material.MaterialPropertyBlock.SetFloat("_Outline", outline);

            material.Renderer.SetPropertyBlock(material.MaterialPropertyBlock);
        }
    }
}