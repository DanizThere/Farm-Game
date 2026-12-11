using System;
using Unity.ProjectAuditor.Editor;
using UnityEngine;
using UnityEngine.Localization;

[Serializable]
public class Quest
{
    public string Id;
    public LocalizedString Description;
    public ObjectiveType Type;
    public string TargetId;
    public int RequiredAmount;
    public int CurrentAmount;

    public bool IsComplete => CurrentAmount >= RequiredAmount;

    public void SetRequiredAmount(int amount)
    {
        RequiredAmount = Mathf.Max(1, amount);

        if (CurrentAmount > RequiredAmount)
            CurrentAmount = RequiredAmount;
    }

    public int AddProgress(int amount = 1)
    {
        if (amount <= 0) return 0;
        int before = CurrentAmount;
        CurrentAmount = Mathf.Min(CurrentAmount + amount, RequiredAmount);
        return CurrentAmount - before;
    }

    public void SetProgress(int amount)
    {
        CurrentAmount = Mathf.Clamp(amount, 0, RequiredAmount);
    }

    public void ResetProgress()
    {
        CurrentAmount = 0;
    }

    public Quest Clone()
    {
        return new Quest
        {
            Id = Id,
            Description = Description,
            Type = Type,
            TargetId = TargetId,
            RequiredAmount = RequiredAmount,
            CurrentAmount = 0
        };
    }
}

public enum QuestState 
{ 
    Inactive, 
    Active, 
    Completed,
    ReadyToTurnIn,
    Failed 
}

public enum ObjectiveType 
{ 
    Kill, 
    Collect,
    Reach, 
    Talk, 
    Custom 
}
