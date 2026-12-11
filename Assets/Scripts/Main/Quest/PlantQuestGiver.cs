using System.Linq;
using UnityEngine;

public class PlantQuestGiver : MonoBehaviour
{
    [SerializeField] private QuestGiverData _data;
    [SerializeField] private string _npcId;

    private QuestGiverRange _range;
    private int _randomAmount;
    private bool _isSelected = false;

    private QuestInstance _questInstance;
    private QuestManager _questManager;
    private TimeManager _timeManager;

    private void Start()
    {
        _questManager = ServiceLocator.Instance.GetService<QuestManager>();
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();

        _timeManager.OnDayChange += FailQuest;
    }

    private void OnDestroy()
    {
        _timeManager.OnDayChange -= FailQuest;
    }

    private void Update()
    {
        if (_timeManager.CurrentStage >= DayStage.Evening && _timeManager.CurrentStage < DayStage.Day) return;
        if (_isSelected == true) return;

        _isSelected = true;
        _range = _data.RandomSelect();
        _randomAmount = Random.Range(1, _range.DefaultAmount);
    }

    public bool QuestNotPicked(out QuestGiverRange range, out int randomAmount)
    {
        var exist = _isSelected && _questManager.GetActiveByGiver(_npcId) == null;
        randomAmount = _randomAmount;
        range = _range;
        return exist;
    }

    public bool QuestIsReadyToTurn()
    {
        var exist = _isSelected && _questManager.GetReadyToTurnInByNpc(_npcId) != null;
        return exist;
    }

    public void SubmitQuest()
    {
        _questManager.TryTurnInFromNpc(_npcId);

        _isSelected = false;
    }

    public void GiveQuest()
    {
        _questInstance = _questManager.StartQuestFromGiver(_range.QuestId, _npcId);
        _questManager.SetObjectiveRequired(_questInstance.InstanceId, _range.ObjectiveId, _randomAmount);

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

    private void FailQuest()
    {
        if(_questInstance != null)
        {
            _questManager.FailQuest(_questInstance.InstanceId);
        }
        _isSelected = false;
    }
}
