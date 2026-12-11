using UnityEngine;

public abstract class OnChangeStageEvent : ScriptableObject
{
    public abstract void Invoke(Plant plant);
}