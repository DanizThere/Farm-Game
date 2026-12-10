using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeView : View
{
    [SerializeField] private Image _panelImage;

    [SerializeField] private TextMeshProUGUI _resultName;
    [SerializeField] private Image _resultImage;

    [SerializeField] private Color _allowedColor;
    [SerializeField] private Color _notAllowedColor;

    private int _index;
    private CraftTable _craftTable;
    public void Construct(bool isAllowed, CraftTable craftTable, int index)
    {
        var color = isAllowed ? _allowedColor : _notAllowedColor;
        _index = index;
        _craftTable = craftTable;
        _panelImage.color = color;

        var recipe = _craftTable.GetRecipe(_index);

        _resultImage.sprite = recipe.Result.Icon;
        _resultName.text = $"{recipe.Result.Name.GetLocalizedStringSafe()} (x{recipe.ResultCount})";
    }

    public Recipe GetRecipe()
    {
        return _craftTable.GetRecipe(_index);
    }
}
