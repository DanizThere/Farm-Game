using TMPro;
using UnityEngine;

public class QuestView : View
{
    [SerializeField] private TextMeshProUGUI _questLogText;
    private QuestManager _questManager;

    private void Start()
    {
        _questManager = ServiceLocator.Instance.GetService<QuestManager>();

        _questManager.OnQuestStarted += Refresh;
        _questManager.OnQuestUpdated += Refresh;
        _questManager.OnQuestReadyToTurnIn += Refresh;

        Refresh();
    }

    private void OnDestroy()
    {
        _questManager.OnQuestStarted -= Refresh;
        _questManager.OnQuestUpdated -= Refresh;
        _questManager.OnQuestReadyToTurnIn -= Refresh;
    }

    private void Refresh(QuestInstance instance)
    {
        Refresh();
    }

    private void Refresh()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var q in _questManager.GetActiveQuests())
        {
            sb.AppendLine($"<b>{q.Data.Title}</b>");
            foreach (var obj in q.Objectives)   // <-- q.objectives, не q.data.objectives!
                sb.AppendLine($" • {obj.Description.GetLocalizedStringSafe()} [{obj.CurrentAmount}/{obj.RequiredAmount}]" +
                              (obj.IsComplete ? " ✓" : $" (осталось: {obj.RequiredAmount - obj.CurrentAmount})"));
            sb.AppendLine();
        }
        _questLogText.text = sb.Length > 0 ? sb.ToString() : "Нет активных квестов";
    }
}
