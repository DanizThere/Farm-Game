using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftTableView : View, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI _recipeName;
    [SerializeField] private Transform _recipeUIParent;
    [SerializeField] private Button _craftButton;
    [SerializeField] private GameObject _panel;

    private CraftTable _craftTable;
    private List<RecipeView> _recipes = new();

    private int _currentSelectedIndex = -1;

    public void Construct(CraftTable craftTable)
    {
        _craftTable = craftTable;
        _craftButton.onClick.AddListener(Craft);

        CreateUI();
    }

    private void Craft()
    {
        if (_craftTable.Craft(_currentSelectedIndex))
        {
            _craftTable.SetupRecipes();
            CreateUI();
            _currentSelectedIndex = -1;
            
            print("i crafted smth");
            return;
        }

        print("i not crafted smth");
    }

    private void CreateUI()
    {
        foreach (var ui in _recipes)
        {
            Destroy(ui.gameObject);
        }
        _recipes.Clear();

        var viewController = ServiceLocator.Instance.GetService<ViewController>();
        var uiPrefab = viewController.Get<RecipeView>();

        for (int i = 0; i < _craftTable.Count; i++)
        {
            var isAllowedRecipe = _craftTable.IsAllowedCraft(i);

            var instance = Instantiate(uiPrefab, _recipeUIParent);
            instance.Construct(isAllowedRecipe, _craftTable, i);
            _recipes.Add(instance);
        }

        _panel.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_currentSelectedIndex > -1) return;

        var target = eventData.pointerCurrentRaycast.gameObject;

        RecipeView recipe = target != null
            ? target.GetComponentInParent<RecipeView>()
            : null;

        if (recipe != null)
        {
            _panel.SetActive(true);
            _recipeName.text = recipe.GetRecipe().Result.Name.GetLocalizedStringSafe();
            _currentSelectedIndex = _recipes.IndexOf(recipe);
            _craftButton.interactable = _craftTable.IsAllowedCraft(_currentSelectedIndex);
            return;
        }

        if (!_panel.activeSelf)
            return;

        _panel.SetActive(false);
        _currentSelectedIndex = -1;
        _recipeName.text = string.Empty;
    }
}
