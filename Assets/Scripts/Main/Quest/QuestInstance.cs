using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class QuestInstance
{
    public string InstanceId;
    public QuestData Data;
    public QuestState state = QuestState.Inactive;
    public Quest[] Objectives;

    public string GiverId;
    public string TurnInId;

    public QuestInstance(QuestData data, string giverId, string turnInId = null)
    {
        InstanceId = Guid.NewGuid().ToString();
        Data = data;
        GiverId = giverId;
        TurnInId = string.IsNullOrEmpty(turnInId) ? GiverId : turnInId;

        Objectives = new Quest[data.Objectives.Count];
        for (int i = 0; i < data.Objectives.Count; i++)
            Objectives[i] = data.Objectives[i].Clone();
    }

    public bool AreAllObjectivesComplete()
    {
        foreach (var obj in Objectives)
            if (!obj.IsComplete) return false;
        return true;
    }

    public Quest FindObjective(string id)
    {
        foreach (var obj in Objectives)
            if (obj.Id == id) return obj;
        return null;
    }
}
