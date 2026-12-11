using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using Random = UnityEngine.Random;

[RequireComponent(typeof(PlantHealth))]
[RequireComponent(typeof(PlantsRagdoll))]
[RequireComponent(typeof(PlantQuestGiver))]
public class Plant : NPC
{
    public string PlantId;
    public bool IsSleeping = false;
    public System.Action OnDeath = delegate { };
    public PlantStageConfig CurrentConfig => _currentConfig;
    public PlantHealth Health => _plantHealth;
    public PlantsRagdoll Ragdoll => _plantsRagdoll;

    [SerializeField] private List<PlantStageConfig> _stageConfigs = new();
    [SerializeField] private Seed _prefab;
    [SerializeField] private Fetus _fetus;

    [Header("Options")]
    [SerializeField] private DialogueOption _needSomethingOption;
    [SerializeField] private DialogueOption _tryTurnInFromNpcOption;
    private PlantQuestGiver _plantQuestGiver;

    [SerializeField] private DayStage _growStage = DayStage.Night;
    [SerializeField] private bool _isTick;
    private Vector3 _homePosition;


    private PlantHealth _plantHealth;
    private PlantsRagdoll _plantsRagdoll;
    private PlantStageConfig _currentConfig;

    private float _stageProgress;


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
    }

    public void Init(Vector3 homePosition)
    {
        _plantHealth = GetComponent<PlantHealth>();
        _plantsRagdoll = GetComponent<PlantsRagdoll>();
        _plantQuestGiver = GetComponent<PlantQuestGiver>();

        _plantsRagdoll.Initialize(this);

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

        var options = new List<DialogueOption>();

        if (_plantQuestGiver.QuestIsReadyToTurn())
        {
            var inline = new InlineDialogueEvent();
            inline.OnInvoke += _plantQuestGiver.SubmitQuest;

            _tryTurnInFromNpcOption.NextNode.Nodes[^1].OnEndEvent.Add(inline);
            options.Add(_tryTurnInFromNpcOption);
        }

        if (_plantQuestGiver.QuestNotPicked(out var range, out var randomAmount))
        {
            var nodes = _needSomethingOption.NextNode;
            foreach(var node in nodes.Nodes)
            {
                if (node.TextKey.ContainsKey("deadline"))
                {
                    var itemNameVariable = node.TextKey["item-name"] as StringVariable;
                    var itemCountVariable = node.TextKey["item-count"] as IntVariable;
                    var deadlineVariable = node.TextKey["deadline"] as StringVariable;
                    itemNameVariable.Value = range.ObjectiveId;
                    itemCountVariable.Value = randomAmount;
                    deadlineVariable.Value = DayStage.Evening.ToString();

                    var inlineEvent = new InlineDialogueEvent();
                    inlineEvent.OnInvoke += _plantQuestGiver.GiveQuest;

                    node.OnEndEvent.Add(inlineEvent);
                }
            }
            options.Add(_needSomethingOption);
        }

        options.AddRange(_currentConfig.Options);

        _sensor.DialogueHandler.StartDialogueWithOptions(options);
    }

    public void Kill()
    {
        _plantHealth.Kill();
        SetStage(PlantStage.Dead);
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

    public void SetStage(PlantStage plantStage)
    {
        var requiredStage = _stageConfigs.FirstOrDefault(x => x.Stage == plantStage);
        if(requiredStage == null)
        {
            print($"{plantStage} is null");
            return;
        }

        _currentConfig = requiredStage;
        _stageProgress = 0f;

        HandleStageChange();
    }

    public void StartDecay()
    {
        StartCoroutine(DecayEnumerator());
    }

    private void HandleDeath()
    {
        _timeManager.OnDayChange -= Grow;
        _plantsRagdoll.EnableRagdoll();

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

    private void HandleStageChange()
    {
        foreach(var e in _currentConfig.OnChangeEvents)
        {
            e.Invoke(this);
        }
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