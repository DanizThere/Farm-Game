using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class MaskImage : Image
{
    [Header("Shader Parameters")]
    [Tooltip("Время смешивания от 0 до 1")]
    public float lerpTime = 0.5f;

    public Texture2D firstTexture;
    public Texture2D secondTexture;

    private Material _cachedMaterial;

    public override Material GetModifiedMaterial(Material baseMaterial)
    {
        var modifiedMaterial = base.GetModifiedMaterial(baseMaterial);
        _cachedMaterial = modifiedMaterial;

        ApplyProperties(modifiedMaterial);

        return modifiedMaterial;
    }

    private void ApplyProperties(Material mat)
    {
        if (mat == null) return;

        // Устанавливаем значение LerpTime
        // Имя свойства должно соответствовать имени в Shader Graph (Reference)
        if (mat.HasProperty("_LerpTime"))
        {
            mat.SetFloat("_LerpTime", lerpTime);
        }

        // Устанавливаем текстуры, если они заданы
        if (firstTexture != null && mat.HasProperty("_FirstTexture"))
        {
            mat.SetTexture("_FirstTexture", firstTexture);
        }

        if (secondTexture != null && mat.HasProperty("_SecondTexture"))
        {
            mat.SetTexture("_SecondTexture", secondTexture);
        }
    }

    private void Update()
    {
        if (_cachedMaterial != null)
        {
            ApplyProperties(_cachedMaterial);
        }
    }
}
