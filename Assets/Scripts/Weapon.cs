using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class Weapon : MonoBehaviour
{
    [SerializeField] protected float _damage;

    [SerializeField] protected Vector2 _attackBoxSize = new Vector2(1.5f, 1f);
    [SerializeField] protected Rigidbody2D _rb;
    [SerializeField] protected CharacterMovement _movement;
    [SerializeField] protected ContactFilter2D _enemyFilter;
    [SerializeField] protected Transform[] _attackPoints;
    [SerializeField] protected int _currentIndex;

    protected const string _blocksTag = "Block", _playersTag = "Player";

    protected readonly Collider2D[] _hitResults = new Collider2D[10];

    public virtual void AttackBox()
    {
        int hitCount = Physics2D.OverlapBox(_attackPoints[_currentIndex].position, _attackBoxSize, 0f, _enemyFilter, _hitResults);
        IDamageable enemy = null;
        for (int i = 0; i < hitCount; i++)
        {
            if (_hitResults[i].isTrigger)
                continue;

            IBlockable blockable = _hitResults[i].GetComponent(typeof(IBlockable)) as IBlockable;
            if (blockable != null)
            {
                blockable.OnBlock(_movement, _rb);
                return;
            }

            if (_hitResults[i].gameObject != gameObject && _hitResults[i].TryGetComponent(out IDamageable damageble))
                enemy = damageble;
        }

        if (enemy != null && enemy != GetComponent<IDamageable>())
            enemy.TakeDamage(_damage);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (_attackPoints[_currentIndex] == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_attackPoints[_currentIndex].position, _attackBoxSize);
    }
}
