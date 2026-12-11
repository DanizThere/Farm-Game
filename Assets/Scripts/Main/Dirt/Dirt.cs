using System;
using UnityEngine;

public class Dirt : MonoBehaviour
{
    public bool IsPlaceable => _currentPlant == null;
    public Plant Plant => _currentPlant;
    public Vector2Int DirtPosition => _dirtPosition;
    [SerializeField] private SkinnedMeshRenderer _mesh;
    [SerializeField] private Transform _plantTransform;
    [SerializeField] private ParticleSystem _digParticles;
    private Vector2Int _dirtPosition;
    private TimeManager _timeManager;
    private Plant _currentPlant;
    private int _meshIndex;

    private void OnDestroy()
    {
        //_timeManager.OnChangeStage -= OnChangeStage;
    }

    private void Start()
    {
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        _timeManager.OnChangeStage += OnChangeStage;
    }

    public void InitializePosition(int x, int y, float yPos, TimeManager timeManager)
    {
        _dirtPosition = new Vector2Int(x, y);
        transform.position = new Vector3(x, yPos, y);

        _meshIndex = _mesh.sharedMesh.GetBlendShapeIndex("Digged");
    }

    public void InstantiatePlant(Plant plant, System.Action onSuccess = null, Heritables heritables = null)
    {
        if (!IsPlaceable) return;
        if (plant == null) return;

        var go = Instantiate(plant);
        _currentPlant = go;
        _currentPlant.Init(_plantTransform.position);
        _currentPlant.OnDeath += DestroyPlant;

        if (heritables != null)
        {
            _currentPlant.Health.MaxHealth = heritables.MaxHealth;
            _currentPlant.Health.MaxImmunity = heritables.MaxImmunity;
        }

        _mesh.SetBlendShapeWeight(_meshIndex, 0);

        ServiceLocator.Instance.GetService<SFXManager>().Play(transform.position, "Bury", .5f, is3D: true);

        onSuccess?.Invoke();
    }

    public void Dig()
    {
        if (!IsPlaceable) return;

        _digParticles.Play();
        ServiceLocator.Instance.GetService<SFXManager>().Play(transform.position, "Dig", .5f, is3D: true);
        _mesh.SetBlendShapeWeight(_meshIndex, 100);
    }

    private void OnChangeStage()
    {

    }

    private void DestroyPlant()
    {
        _currentPlant = null;
    }
}
