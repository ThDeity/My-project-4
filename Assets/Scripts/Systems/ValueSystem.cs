using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class ValueSystem
{
    [SerializeField] private ValueEvent ValueChanged = new();

    private float _value;
    private float _valueMax;

    public float Value => _value;
    public float MaxValue => _valueMax;

    public float NormalizedValue => _valueMax > 0 ?  _value / _valueMax : 0;

    public void Setup(float value)
    {
        _value = _valueMax = Mathf.Max(0f, value);
        SayChanged();
    }

    public void SetupMax(float max)
    {
        _valueMax = Mathf.Max(0f, max);
        _value = Mathf.Clamp(_value, 0f, _valueMax);
        SayChanged();
    }

    public void AddValue(float value)
    {
        if (_value <= 0) return;

        _value = Mathf.Min(_value + value, _valueMax);
        SayChanged();
    }

    public void RemoveValue(float value)
    {
        if (_value <= 0) return;

        _value = Mathf.Max(0f, _value - value);
        SayChanged();
    }

    private void SayChanged() => ValueChanged.Invoke(NormalizedValue);
}

[System.Serializable]
public class ValueEvent : UnityEvent<float> { }