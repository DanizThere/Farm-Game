using System;
using UnityEngine;

public interface IPauseable
{
    public float TimeScale { get; set; }
    public void ResetTimeScale();
    public void SetTimeScale(float timescale);
}