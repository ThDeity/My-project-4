using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float _maxHp;
    [SerializeField] protected ValueSystem _bar = new ValueSystem();

    public float CurrentHp => _bar.Value;
    public float MaxHp => _bar.MaxValue;
    public bool IsDead => CurrentHp <= 0;

    private void Start()
    {
        _bar.Setup(_maxHp);
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0 || IsDead)
            return;

        _bar.RemoveValue(damage);

        if (CurrentHp <= 0)
            Die();
    }

    protected virtual void Die() => SceneManager.LoadScene(0);
}
