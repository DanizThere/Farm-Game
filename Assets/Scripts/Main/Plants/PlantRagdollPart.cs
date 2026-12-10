using System;
using UnityEngine;

public class PlantRagdollPart : MonoBehaviour
{
    public RagdollPart RagdollPart = RagdollPart.Default;
    private Plant _plant;
    private Rigidbody _rb;

    public void Initialize(Plant plant)
    {
        _plant = plant;
        _rb = GetComponent<Rigidbody>();
    }

    public void Enable()
    {
        _rb.isKinematic = false;
    }

    public void Disable()
    {
        _rb.isKinematic = true;
    }

    public Plant GetPlant()
    {
        return _plant;
    }
}

public enum RagdollPart
{
    Default,
    Hand,
    Leg,
    Booty,
    Head,
    Thigh
}
