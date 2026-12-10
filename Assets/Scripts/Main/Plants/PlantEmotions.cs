using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(DialogueHandler))]
[RequireComponent(typeof(CommentaryHandler))]
public class PlantEmotions : MonoBehaviour
{
    [SerializeField] private Transform _startTransform;
    [SerializeField] private List<PlantAttributeEmotion> _attributes = new();
    [SerializeField] private DialogueNodeGroup _checkHealth;
    [SerializeField] private List<Plant> _plantsRelationships = new();

    private List<CurrentPlantAttributeEmotion> _currentAtttributes = new();
    private Plant _plant;
    private CommentaryHandler _commentaryHandler;
    private DialogueHandler _dialogueHandler;

    private void Awake()
    {
        _plant = GetComponent<Plant>();
        _commentaryHandler = GetComponent<CommentaryHandler>();
        _dialogueHandler = GetComponent<DialogueHandler>();

        _currentAtttributes.AddRange(_attributes.Select(x => new CurrentPlantAttributeEmotion
        {
            AttributeId = x.Attribute.Id,
            MinValueToEmote = x.MinValueToEmote,
            Periodicity = x.Periodicity,
            Timer = 0f
        }));
    }

    public void Tick(float deltaTime, PlantHealth health)
    {
        foreach(var attribute in _currentAtttributes)
        {
            var healthAttribute = health.PlantAttributes.FirstOrDefault(x => x.Id == attribute.AttributeId);
            if (healthAttribute == null) continue;
            if (healthAttribute.CurrentValue > attribute.MinValueToEmote) continue;

            attribute.Timer += deltaTime;
            if (attribute.Timer < attribute.Periodicity) continue;

            _commentaryHandler.Print(_startTransform.position, $"{attribute.AttributeId} сейчас: {healthAttribute.CurrentValue}");
            attribute.Timer = 0;
        }
    }

    public void GrowEmote()
    {
        _commentaryHandler.Print(_startTransform.position, "Кажется, я немного расту");
    }

    public void ReactOnPhysicDeath(Plant plant)
    {
        _commentaryHandler.Print(_startTransform.position, "Вот и мою подругу постигла погибель. Я буду тебя помнить...");
    }

    public void ReactOnViolatedDeath(Plant plant)
    {
        _commentaryHandler.Print(_startTransform.position, "Ах ты! Чтоб тебя настигло правосудие, убийца!");
    }
}
