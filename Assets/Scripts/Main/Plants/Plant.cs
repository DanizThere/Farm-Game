using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(PlantHealth))]
[RequireComponent(typeof(PlantEmotions))]
[RequireComponent(typeof(PlantsAnimator))]
[RequireComponent(typeof(PlantsRagdoll))]
[RequireComponent(typeof(PlantSensor))]
public class Plant : NPC
{
    public string PlantId;
    public bool IsSleeping = false;
    public System.Action OnDeath = delegate { };
    public float Progress => _stageProgress / _currentConfig.Duration;
    public PlantStageConfig CurrentConfig => _currentConfig;
    public PlantHealth Health => _plantHealth;
    public PlantsAnimator Animator => _plantAnimator;
    public PlantsRagdoll Ragdoll => _plantsRagdoll;
    public PlantEmotions Emotion => _plantEmotions;
    public PlantSensor PlantSensor => _plantSensor;

    [SerializeField] private List<PlantStageConfig> _stageConfigs = new();
    [SerializeField] private Seed _prefab;
    [SerializeField] private Fetus _fetus;

    [SerializeField] private DayStage _growStage = DayStage.Night;
    [SerializeField] private float _mutliplyingChance = .5f; 
    [SerializeField] private bool _isTick;
    private Vector3 _homePosition;


    private PlantHealth _plantHealth;
    private PlantEmotions _plantEmotions;
    private PlantsAnimator _plantAnimator;
    private PlantsRagdoll _plantsRagdoll;
    private PlantSensor _plantSensor;
    private PlantStageConfig _currentConfig;

    private float _stageProgress;
    private Coroutine _slapCoroutine;

    private bool _isViolatedDeath;

    private void Update()
    {
        if (!_plantHealth.IsAlive) return;
        if (!_isTick) return;

        NPCUpdate();
    }

    private void OnDestroy()
    {
        _timeManager.OnChangeStage -= Grow;
        _timeManager.OnDayChange -= Tick;
    }

    private void OnValidate()
    {
        _stageConfigs = _stageConfigs.OrderBy(x => x.Stage).ToList();
    }

    private void Tick()
    {
        var value = Time.deltaTime * Random.value * 10;
        _plantHealth.Tick(value, _currentConfig);
        _plantEmotions.Tick(value, _plantHealth);
    }

    public void Init(Vector3 homePosition)
    {
        _plantHealth = GetComponent<PlantHealth>();
        _plantEmotions = GetComponent<PlantEmotions>();
        _plantAnimator = GetComponent<PlantsAnimator>();
        _plantsRagdoll = GetComponent<PlantsRagdoll>();
        _plantSensor = GetComponent<PlantSensor>();

        _plantsRagdoll.Initialize(this);
        _plantSensor.Initialize(this);

        if (_currentConfig == null)
        {
            _currentConfig = _stageConfigs[0];
        }

        _plantHealth.OnDeath += HandleDeath;
        OnDeath += HandleDeath;

        _homePosition = homePosition;
        Sensor.Agent.Warp(homePosition);

        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        _timeManager.OnChangeStage += Grow;
        _timeManager.OnDayChange += Tick;

        InitializeActivity();
    }

    protected override void NPCStart()
    {
        
    }

    public override void StartDialogue(Vector3 position)
    {
        _sensor.DialogueHandler.RotateToAnother(position);
        _sensor.DialogueHandler.StartDialogueWithOptions(_currentConfig.Options);
    }

    public void Kill()
    {
        _isViolatedDeath = true;
        _plantHealth.ModifyHealth(-100);
    }

    public void ApplyDamage(float damage)
    {
        _plantHealth.ModifyHealth(-damage);
    }

    public void ApplyImmunityDamage(float damage)
    {
        _plantHealth.ModifyImmunity(-damage);
    }

    public void ApplyHealth(float value)
    {
        if(_plantHealth.IsAlive)
            _plantHealth.ModifyHealth(value);
    }

    public void ApplyImmunity(float value)
    {
        _plantHealth.ModifyImmunity(value);
    }

    private void Grow()
    {
        if (_timeManager.CurrentStage != _growStage) return;
        if (!_plantHealth.IsAlive) return;

        if (_stageProgress >= _currentConfig.Duration)
        {
            UpdateNextStage();
        }
    }

    public void UpdateNextStage()
    {
        var index = _stageConfigs.IndexOf(_currentConfig) + 1;
        if (index >= _stageConfigs.Count)
        {
            OnDeath?.Invoke();
        }

        var newStage = _stageConfigs[index];
        _currentConfig = newStage;
        _stageProgress = 0f;

        HandleStageChange();
    }

    private void HandleDeath()
    {
        _timeManager.OnDayChange -= Grow;

        if (_isViolatedDeath)
        {
            _plantSensor.SignalizeOnViolatedDeath();
        }
        else
        {
            _plantSensor.SignalizeOnPhysicDeath();
        }

        _plantsRagdoll.EnableRagdoll();
        _plantAnimator.DisableAnimator();

        var chanceValue = Random.value <= _mutliplyingChance ? 2 : 1;

        for(int i = 0; i < chanceValue; i++)
        {
            var position = transform.position + Random.insideUnitSphere;
            position.y = _homePosition.y + .1f;

            var instance = Instantiate(_prefab, position, Quaternion.identity);

            var rb = instance.GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            instance.InstanceId = Guid.NewGuid().ToString();
            instance.Heritables = new Heritables
            {
                MaxImmunity = _plantHealth.MaxImmunity,
                MaxHealth = _plantHealth.MaxHealth,
            };
            instance.transform.position = position;
        }

        StartCoroutine(DecayEnumerator());
    }

    private void HandleStageChange()
    {
        foreach(var e in _currentConfig.OnChangeEvents)
        {
            e.Invoke(this);
        }
    }

    private IEnumerator SlapEnumerator()
    {
        _plantsRagdoll.EnableRagdoll();
        _plantAnimator.DisableAnimator();

        if (!_plantHealth.IsAlive) yield break;

        yield return new WaitForSeconds(.3f);

        _plantsRagdoll.DisableRagdoll();
        _plantAnimator.EnableAnimator();
    }

    private IEnumerator DecayEnumerator()
    {
        var decayShader = Shader.Find("Shader Graphs/Decay");
        var renderers = GetComponentsInChildren<Renderer>().Where(x => x.materials.Any(x => x.shader == decayShader));
        var progress = 0f;

        while(progress < 1f)
        {
            progress += Time.deltaTime;
            foreach(var renderer in renderers)
            {
                var material = renderer.materials.FirstOrDefault(x => x.shader == decayShader);
                material.SetFloat("_DecayProgress", progress);
                renderer.materials = renderer.materials;
            }

            yield return null;
        }
    }

    protected override IActivity SetupActivity(Schedule schedule)
    {
        switch (schedule.ActivityType)
        {
            case ActivityType.Sleep:
                return new PlantSleepBehaviour(_homePosition, _fetus);
            case ActivityType.Work:
                var work = _sensor.GetWorkNearby();
                return new WorkBehaviour(work);
            case ActivityType.Socialize:
                var npc = _sensor.GetNPCNearly();
                return new SocializeBehaviour(this, npc, 2f);
            default:
                return new IdleBehaviour();
        }
    }
}