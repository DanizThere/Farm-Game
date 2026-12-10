using UnityEngine;

public class PlantMedicine : ToolItemObject
{
    [SerializeField] private ConsumableEffect _effect;

    public override void Use()
    {
        if(Raycast(out var hit))
        {
            if(hit.transform.TryGetComponent<PlantRagdollPart>(out var ragdollPart))
            {
                ragdollPart.GetPlant().Health.AddEffect(_effect);
                base.Use();
            }
        }
    }
}
