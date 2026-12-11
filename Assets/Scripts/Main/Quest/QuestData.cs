using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "Quest", menuName = "Quests/Quest")]
public class QuestData : ScriptableObject
{
    public string QuestId;
    public string Title;
    public LocalizedString Description;
    public List<Quest> Objectives = new();
    public QuestReward Reward;
    public List<string> PrerequisiteQuestIds = new();
}
