using System.Linq;
using UnityEngine;

public class QuestGiver : MonoBehaviour, IInteractable
{
    [SerializeField] private QuestGiverData _data;
    [SerializeField] private string _npcId;
    private QuestInstance _questInstance;
    private QuestManager _questManager;

    private void Start()
    {
        _questManager = ServiceLocator.Instance.GetService<QuestManager>();
    }

    public bool CanInteract()
    {
        return true;
    }

    public void OnInteract()
    {
        if (_questManager.TryTurnInFromNpc(_npcId))
        {
            print("success quest");
            return;
        }

        var active = _questManager.GetActiveByGiver(_npcId);
        if (active != null) { Debug.Log("Still in work"); return; }

        var data = _data.RandomSelect();
        if (!_questManager.FindQuestData(data.QuestId))
        {
            print("this quest dont exist");
            return;
        }

        var randomAmount = Random.Range(1, data.DefaultAmount);

        _questInstance = _questManager.StartQuestFromGiver(data.QuestId, _npcId);
        _questManager.SetObjectiveRequired(_questInstance.InstanceId, data.ObjectiveId, randomAmount);

        var inventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
        var groups = inventory.GetSlots().GroupBy(x => x.Item).ToDictionary(x => x.Key, x => x.Count());
        var parts = groups.Select(x => new RecipePart
        {
            Item = x.Key,
            Count = x.Value
        }).ToList();

        foreach (var part in parts)
        {
            _questManager.ReportProgress(ObjectiveType.Collect, part.Item.Id, part.Count);
        }
    }
}
