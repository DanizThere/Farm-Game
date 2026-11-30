using Assets.Scripts.Extenisions;
using UnityEngine;

public class SaveHandler : MonoBehaviour
{
    private Inventory _playerInventory;
    private TimeManager _timeService;
    private GameDbContext _dbContext;
    private RecipeService _recipeService;
    private JsonSaveService _saveService;
    [SerializeField] private InitData _initData;
    [SerializeField] private ItemObjectSave _items;
    [SerializeField] private bool _saveOnQuit = false;

    private PlayerInitializer _player;

    private void OnApplicationQuit()
    {
        if (_saveOnQuit)
            SaveData();
    }

    private void OnDestroy()
    {
        _saveService.OnLoaded -= LoadData;
    }

    public void Initialize(PlayerInitializer player)
    {
        _player = player;

        _saveService = ServiceLocator.Instance.GetService<JsonSaveService>();
        _playerInventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
        _timeService = ServiceLocator.Instance.GetService<TimeManager>();
        _dbContext = ServiceLocator.Instance.GetService<GameDbContext>();
        _recipeService = ServiceLocator.Instance.GetService<RecipeService>();
        _saveService.OnLoaded += LoadData;

        if (_saveService.HasSave) _saveService.Load();
        else
        {
            _saveService.NewGame(_initData);
        }
    }

    public void SaveData()
    {
        _playerInventory.Save(_saveService.Data.Inventory);
        _timeService.Save(ref _saveService.Data.Time);
        _dbContext.SaveNodes(ref _saveService.Data.Dialogues.Ids);
        _player.Save(ref _saveService.Data.Player, ref _saveService.Data.PlayerPosition);
        _items.Save(ref _saveService.Data.Objects);

        _saveService.Save();
    }

    private void LoadData(GameData data)
    {
        _player.Initialize(data.Player, data.PlayerPosition.ToVector());
        _items.Load(data.Objects);
        _recipeService.AddUnlocked(data.UnlockedRecipes);
        _timeService.GetVolume();

        var previousSceneExist = !string.IsNullOrEmpty(ServiceLocator.Instance.GetService<SceneService>().PreviousSceneName);
        if (previousSceneExist) return;
        
        _timeService.Load(data.Time);
        _playerInventory.Load(data.Inventory);
        _dbContext.AddNodes(data.Dialogues.Ids);
    }
}
