using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class DirtController : MonoBehaviour
{
    [SerializeField] private Transform _parent;
    [SerializeField] private Dirt _dirtPrefab;

    [SerializeField] private int _maxWidth;
    [SerializeField] private int _maxLength;

    private List<Dirt> _dirt = new();

    public void CreateDirt(int maxWidth, int maxLength)
    {
        var timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        var places = FindObjectsByType<DigablePlace>();

        foreach(var dirt in _dirt)
        {
            Destroy(dirt.gameObject);
        }
        _dirt.Clear();

        for(int i = -maxWidth; i < maxWidth; i++)
        {
            for(int j = -maxLength; j < maxLength; j++)
            {
                var inArea = places.FirstOrDefault(x => x.CanDig(new Vector3(i, x.transform.position.y, j)));
                if (!inArea) continue;

                var dirt = _dirtPrefab;

                var dirtGO = Instantiate(dirt);
                dirtGO.InitializePosition(i, j, inArea.transform.position.y, timeManager);
                //dirtGO.transform.SetParent(_parent);

                _dirt.Add(dirtGO);
                dirtGO.gameObject.SetActive(false);
            }
        }
    }

    public void DestroyDirt(int x, int y)
    {
        var dirt = GetDirtSlot(x, y);
        if (dirt == null)
        {
            Debug.Log("there is no dirt");
            return;
        }

        Destroy(dirt.gameObject);
    }

    public bool ShowDirt(int x, int y)
    {
        var slot = GetDirtSlot(x, y);

        if(slot != null)
        {
            if (slot.gameObject.activeSelf) return false;

            slot.gameObject.SetActive(true);
            return true;
        }

        return false;
    }

    public Dirt GetDirtSlot(int x, int y)
    {
        var dirtSlot = _dirt.FirstOrDefault(dirt => dirt.DirtPosition.x == x && dirt.DirtPosition.y == y);
        return dirtSlot;
    }

    public void Generate()
    {
        CreateDirt(_maxWidth, _maxLength);
    }
}
