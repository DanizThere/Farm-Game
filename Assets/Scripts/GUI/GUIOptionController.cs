using UnityEngine;

public class GUIOptionController : MonoBehaviour
{
    [SerializeField] private GUIOption[] _options;

    private int _currentIndex;
    private GUIOption _currentOption;

    private void Start()
    {
        Deselect();
    }

    public void Show()
    {
        _currentIndex = 0;
        _currentOption = _options[_currentIndex];
        _currentOption.OnSelect();
    }

    public void Deselect()
    {
        _currentOption = null;

        foreach (var option in _options)
        {
            option.OnDeselect();
        }
    }

    public void IncreaseIndex()
    {
        _currentIndex++;

        if(_currentIndex >= _options.Length)
        {
            _currentIndex = 0;
        }

        foreach(var option in _options)
        {
            option.OnDeselect();
        }

        _currentOption = _options[_currentIndex];
        _currentOption.OnSelect();
    }

    public void DecreaseIndex()
    {
        _currentIndex--;

        if (_currentIndex < 0)
        {
            _currentIndex = _options.Length - 1;
        }

        foreach (var option in _options)
        {
            option.OnDeselect();
        }

        _currentOption = _options[_currentIndex];
        _currentOption.OnSelect();
    }
}
