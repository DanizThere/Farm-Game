using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestGiverData", menuName = "Quests/QuestGiverData")]
public class QuestGiverData : ScriptableObject
{
    public List<QuestGiverRange> Range = new();

    public QuestGiverRange RandomSelect()
    {
        return Range.Random();
    }
}

[Serializable]
public class QuestGiverRange
{
    public ObjectiveType Type;
    public string QuestId;
    public string ObjectiveId;
    public int DefaultAmount = 2;
}