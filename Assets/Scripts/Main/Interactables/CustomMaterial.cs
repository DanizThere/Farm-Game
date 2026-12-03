using UnityEngine;

public class CustomMaterial
{
    public Renderer Renderer;
    public Material Material;
    public MaterialPropertyBlock MaterialPropertyBlock = new();

    public CustomMaterial(Renderer renderer, Material material)
    {
        Renderer = renderer;
        Material = material;
    }
}