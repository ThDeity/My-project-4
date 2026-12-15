using UnityEngine;
using UnityEngine.UI;

public class CharacterHealth : MonoBehaviour, IDamageble
{
    [SerializeField] private float _maxHp, _currentHp;
    [SerializeField] protected ValueSystem _bar = new ValueSystem();

    private void Start()
    {
        _currentHp = _maxHp;
        _bar.Setup(_maxHp);
    }

    public void TakeDamage(float damage)
    {
        _currentHp -= damage;

        _bar.RemoveValue(damage);
    }
}
