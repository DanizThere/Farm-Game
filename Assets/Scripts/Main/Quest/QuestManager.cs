using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class QuestManager : MonoBehaviour, IService
{
    public event Action<QuestInstance> OnQuestStarted;
    public event Action<QuestInstance> OnQuestUpdated;
    public event Action<QuestInstance> OnQuestReadyToTurnIn;
    public event Action<QuestInstance> OnQuestCompleted;
    public event Action<QuestInstance> OnQuestFailed;

    [SerializeField] private List<QuestData> _allQuests = new();
    private readonly Dictionary<string, QuestInstance> _instances = new();

    public QuestInstance StartQuestFromGiver(string questId, string giverId, string turnInId = null)
    {
        var data = FindQuestData(questId);
        if (data == null)
        {
            Debug.LogWarning($"QuestData '{questId}' not found.");
            return null;
        }

        if (string.IsNullOrEmpty(giverId))
        {
            Debug.LogWarning($"StartQuestFromGiver: giverId is empty for quest '{questId}'.");
            return null;
        }

        if (!CanGiveQuest(data, giverId))
        {
            Debug.Log($"NPC '{giverId}' cannot give quest '{questId}' right now.");
            return null;
        }

        var inst = new QuestInstance(data, giverId, turnInId)
        {
            state = QuestState.Active
        };

        _instances[inst.InstanceId] = inst;
        OnQuestStarted?.Invoke(inst);
        Debug.Log($"Quest started: '{data.Title}' instance={inst.InstanceId} giver={giverId} turnIn={inst.TurnInId}");
        return inst;
    }

    public bool CanGiveQuest(QuestData data, string giverId)
    {
        if (data == null || string.IsNullOrEmpty(giverId)) return false;

        foreach (var pre in data.PrerequisiteQuestIds)
            if (!IsQuestCompletedAnyInstance(pre))
                return false;

        var byGiver = GetInstancesByGiver(giverId);
        return true;
    }
    public void ReportProgress(ObjectiveType type, string targetId, int amount = 1)
    {
        if (amount <= 0) return;
        bool anyUpdated = false;

        foreach (var q in _instances.Values.ToList())
        {
            if (q.state != QuestState.Active) continue;

            bool instanceUpdated = false;
            foreach (var obj in q.Objectives)
            {
                if (obj.IsComplete) continue;
                if (obj.Type != type || obj.TargetId != targetId) continue;

                if (obj.AddProgress(amount) > 0)
                {
                    instanceUpdated = true;
                    anyUpdated = true;
                }
            }

            if (instanceUpdated && q.AreAllObjectivesComplete())
            {
                q.state = QuestState.ReadyToTurnIn;
                OnQuestReadyToTurnIn?.Invoke(q);
                Debug.Log($"Quest ready to turn in: '{q.Data.Title}' (instance={q.InstanceId})");
            }
        }

        if (anyUpdated)
        {
            foreach (var q in GetActiveQuests())
                OnQuestUpdated?.Invoke(q);
        }
    }
    public bool ReportProgressForInstance(string instanceId, ObjectiveType type, string targetId, int amount = 1)
    {
        if (!_instances.TryGetValue(instanceId, out var q)) return false;
        if (q.state != QuestState.Active || amount <= 0) return false;

        bool updated = false;
        foreach (var obj in q.Objectives)
        {
            if (obj.IsComplete) continue;
            if (obj.Type != type || obj.TargetId != targetId) continue;
            if (obj.AddProgress(amount) > 0) updated = true;
        }

        if (updated)
        {
            OnQuestUpdated?.Invoke(q);
            if (q.AreAllObjectivesComplete())
            {
                q.state = QuestState.ReadyToTurnIn;
                OnQuestReadyToTurnIn?.Invoke(q);
            }
        }
        return updated;
    }

    public bool TurnInQuest(string instanceId, string npcId)
    {
        if (!_instances.TryGetValue(instanceId, out var q)) return false;

        if (q.state != QuestState.ReadyToTurnIn)
        {
            Debug.Log($"TurnInQuest: instance {instanceId} is not ReadyToTurnIn.");
            return false;
        }

        if (q.TurnInId != npcId)
        {
            Debug.Log($"TurnInQuest: instance {instanceId} must be turned in to '{q.TurnInId}', not '{npcId}'.");
            return false;
        }

        q.state = QuestState.Completed;
        GrantReward(q.Data.Reward);
        OnQuestCompleted?.Invoke(q);
        Debug.Log($"Quest turned in: '{q.Data.Title}' instance={instanceId} to={npcId}");

        return true;
    }

    public bool TryTurnInFromNpc(string npcId)
    {
        foreach (var q in _instances.Values)
        {
            if (q.state != QuestState.ReadyToTurnIn) continue;
            if (q.TurnInId != npcId) continue;
            return TurnInQuest(q.InstanceId, npcId);
        }
        return false;
    }

    public bool FailQuest(string instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out var q)) return false;
        if (q.state != QuestState.Active && q.state != QuestState.ReadyToTurnIn) return false;

        q.state = QuestState.Failed;
        OnQuestFailed?.Invoke(q);
        Debug.Log($"Quest failed: '{q.Data.Title}' instance={instanceId}");
        return true;
    }

    public bool SetObjectiveRequired(string instanceId, string objectiveId, int requiredAmount)
    {
        if (!_instances.TryGetValue(instanceId, out var q)) return false;
        if (q.state != QuestState.Active && q.state != QuestState.ReadyToTurnIn) return false;

        var obj = q.FindObjective(objectiveId);
        if (obj == null) return false;

        obj.SetRequiredAmount(requiredAmount);
        OnQuestUpdated?.Invoke(q);

        if (q.state == QuestState.Active && q.AreAllObjectivesComplete())
        {
            q.state = QuestState.ReadyToTurnIn;
            OnQuestReadyToTurnIn?.Invoke(q);
        }
        return true;
    }

    public int SetObjectiveRequiredInAllActive(string objectiveId, int requiredAmount)
    {
        var changed = 0;
        foreach (var q in _instances.Values.ToList())
        {
            if (q.state != QuestState.Active) continue;
            var obj = q.FindObjective(objectiveId);
            if (obj == null) continue;

            obj.SetRequiredAmount(requiredAmount);
            OnQuestUpdated?.Invoke(q);
            changed++;

            if (q.AreAllObjectivesComplete())
            {
                q.state = QuestState.ReadyToTurnIn;
                OnQuestReadyToTurnIn?.Invoke(q);
            }
        }
        return changed;
    }

    public bool SetObjectiveProgress(string instanceId, string objectiveId, int progress)
    {
        if (!_instances.TryGetValue(instanceId, out var q)) return false;
        var obj = q.FindObjective(objectiveId);
        if (obj == null) return false;

        obj.SetProgress(progress);
        OnQuestUpdated?.Invoke(q);

        if (q.state == QuestState.Active && q.AreAllObjectivesComplete())
        {
            q.state = QuestState.ReadyToTurnIn;
            OnQuestReadyToTurnIn?.Invoke(q);
        }
        return true;
    }


    public QuestData FindQuestData(string questId)
        => _allQuests.FirstOrDefault(q => q != null && q.QuestId == questId);

    public QuestInstance GetInstance(string instanceId)
        => _instances.TryGetValue(instanceId, out var q) ? q : null;

    public IEnumerable<QuestInstance> GetInstancesByGiver(string giverId)
        => _instances.Values.Where(q => q.GiverId == giverId);

    public IEnumerable<QuestInstance> GetInstancesByQuestId(string questId)
        => _instances.Values.Where(q => q.Data.QuestId == questId);

    public QuestInstance GetActiveByGiver(string giverId)
        => _instances.Values.FirstOrDefault(q =>
            q.GiverId == giverId &&
            (q.state == QuestState.Active || q.state == QuestState.ReadyToTurnIn));

    public QuestInstance GetReadyToTurnInByNpc(string npcId)
        => _instances.Values.FirstOrDefault(q =>
            q.state == QuestState.ReadyToTurnIn && q.TurnInId == npcId);

    public IEnumerable<QuestInstance> GetActiveQuests()
        => _instances.Values.Where(q =>
            q.state == QuestState.Active || q.state == QuestState.ReadyToTurnIn);

    public bool IsQuestCompletedAnyInstance(string questId)
        => _instances.Values.Any(q =>
            q.Data.QuestId == questId && q.state == QuestState.Completed);

    public bool IsQuestActiveAnyInstance(string questId)
        => _instances.Values.Any(q =>
            q.Data.QuestId == questId &&
            (q.state == QuestState.Active || q.state == QuestState.ReadyToTurnIn));

    private void GrantReward(QuestReward reward)
    {
        if (reward == null) return;

        reward.Reward();
    }
}
