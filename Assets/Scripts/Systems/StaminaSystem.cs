using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    [SerializeField] private Transform[] _staminaBars;
    [SerializeField] private float _recoveryTime;

    private float _currentStamina;

    public float CurrentStamina => _currentStamina;
    public float MaxStamina => _staminaBars.Length;

    private void Awake()
    {
        _currentStamina = MaxStamina;
        UpdateUI();
    }

    private void Update() => Recover();

    public bool TryConsume(float amount)
    {
        if (amount <= 0 || _currentStamina < amount)
            return false;

        _currentStamina -= amount;

        UpdateUI();

        return true;
    }

    private void Recover()
    {
        if (_currentStamina >= MaxStamina || _recoveryTime <= 0)
            return;

        _currentStamina += Time.deltaTime * MaxStamina / _recoveryTime;
        _currentStamina = Mathf.Min(_currentStamina, MaxStamina);

        UpdateUI();
    }

    private void UpdateUI()
    {
        for (int i = 0; i < _staminaBars.Length; i++)
        {
            float fillamount = Mathf.Clamp01(_currentStamina - i);

            Vector3 scale = _staminaBars[i].localScale;
            scale.x = fillamount;

            _staminaBars[i].localScale = scale;
        }
    }
}
