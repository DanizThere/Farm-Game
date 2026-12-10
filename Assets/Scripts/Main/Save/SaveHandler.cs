using Assets.Scripts.Extenisions;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveHandler : MonoBehaviour
{
    private Inventory _playerInventory;
    private TimeManager _timeService;
    private GameDbContext _dbContext;
    private RecipeService _recipeService;
    private JsonSaveService _saveService;
    private SceneService _sceneService;
    [SerializeField] private InitData _initData;
    [SerializeField] private ItemObjectSave _items;
    [SerializeField] private bool _saveOnQuit = false;

    private PlayerInitializer _player;

    private string _sceneName;

    private void OnApplicationQuit()
    {
        if (_sceneService.HasPreviousScene())
        {
            _sceneName = SceneManager.GetActiveScene().name;
        }
        if (_saveOnQuit)
            SaveData();
    }

    private void OnDestroy()
    {
        _saveService.OnLoaded -= LoadData;
    }

    public void LoadScene()
    {
        _sceneService.LoadSceneToGameplay();
    }

    public void Initialize(PlayerInitializer player)
    {
        _player = player;

        _saveService = ServiceLocator.Instance.GetService<JsonSaveService>();
        _playerInventory = ServiceLocator.Instance.GetService<InventoryController>().Inventory;
        _timeService = ServiceLocator.Instance.GetService<TimeManager>();
        _dbContext = ServiceLocator.Instance.GetService<GameDbContext>();
        _recipeService = ServiceLocator.Instance.GetService<RecipeService>();
        _sceneService = ServiceLocator.Instance.GetService<SceneService>();
        _saveService.OnLoaded += LoadData;

        if (_saveService.HasSave) _saveService.Load();
        else
        {
            _saveService.NewGame(_initData);
        }
    }

    public void SaveData()
    {
        _saveService.Data.SceneName = _sceneName;
        _playerInventory.Save(_saveService.Data.Inventory);
        _timeService.Save(ref _saveService.Data.Time);
        _dbContext.SaveNodes(ref _saveService.Data.Dialogues.Ids);
        _player.Save(ref _saveService.Data.Player, ref _saveService.Data.PlayerPosition);
        _items.Save(ref _saveService.Data.Objects);

        _saveService.Save();
    }

    private void LoadData(GameData data)
    {
        _sceneService.SetSceneName(data.SceneName);

        _player.Initialize(data.Player, data.PlayerPosition.ToVector());
        _items.Load(data.Objects);
        _recipeService.AddUnlocked(data.UnlockedRecipes);
        _timeService.GetVolume();
        _timeService.GetPlayer();

        if (_sceneService.HasPreviousScene()) return;
        
        _timeService.Load(data.Time);
        _playerInventory.Load(data.Inventory);
        _dbContext.AddNodes(data.Dialogues.Ids);
    }
}
