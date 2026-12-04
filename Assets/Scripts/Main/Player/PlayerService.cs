using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerService : IService
{
    public float Hunger => _hunger;
    public float Force => _force;
    public float Money => _money;

    private float _defaultHunger = 100;
    private float _defaultForce = 100;

    private FixedSizeQueue<string> _foodQuery = new(10);

    private float _hunger;
    private float _force;
    private float _money;

    private float _eval;

    public PlayerService(float valEval = 100, float hunger = 0, float force = 0, float money = 0)
    {
        _eval = valEval;
        _hunger = hunger <= 0 ? _defaultHunger : hunger;
        _force = force <= 0 ? _defaultForce : force;
        _money = money;
    }

    public void AppendMoney(float value, bool force = false)
    {
        var newValue = _money + value;
        if (newValue < 0f && !force) return;

        _money = newValue;
    }

    public void Eval()
    {
        var randValue = Random.Range(0, _foodQuery.Count);
        for (int i = 0; i < randValue; i++)
        {
            _foodQuery.Dequeue();
        }

        var val = Time.deltaTime * _eval;

        _hunger = Mathf.Clamp(_hunger - val, 0f, 100f);
        _force = Mathf.Clamp(_force - val * ((100 - _hunger) / 100), 0f, 100f);
    }

    public void Eat(float saturation, string foodType, AnimationCurve saturateEval)
    {
        var similars = saturateEval.Evaluate(_foodQuery.GetSimilarCount(foodType) / 10);
        _hunger = Mathf.Clamp(_hunger + saturation * similars, 0, 100f);

        _foodQuery.Enqueue(foodType);
    }
}
