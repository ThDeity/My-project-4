using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class Weapon : MonoBehaviour
{
    [SerializeField] protected float _damage;

    [SerializeField] private Vector2 _attackBoxSize = new Vector2(1.5f, 1f);
    [SerializeField] private ContactFilter2D _enemyFilter;
    [SerializeField] private Transform[] _attackPoints;
    [SerializeField] private int _currentIndex;

    protected const string _blocksTag = "Block", _playersTag = "Player";

    protected readonly Collider2D[] _hitResults = new Collider2D[10];

    public void AttackBox()
    {
        int hitCount = Physics2D.OverlapBox(_attackPoints[_currentIndex].position, _attackBoxSize, 0f, _enemyFilter, _hitResults);
        IDamageble enemy = null;
        for (int i = 0; i < hitCount; i++)
        {
            if (_hitResults[i].tag == _blocksTag){
                _hitResults[i].GetComponent<Block>().OnBlock(GetComponent<CharacterMovement>());
                return;
            }

            if (_hitResults[i] != gameObject && _hitResults[i].TryGetComponent(out IDamageble damageble))
                enemy = damageble;
        }

        if (enemy != null && enemy != GetComponent<IDamageble>())
            enemy.TakeDamage(_damage);
    }

    private void OnDrawGizmosSelected()
    {
        if (_attackPoints[_currentIndex] == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_attackPoints[_currentIndex].position, _attackBoxSize);
    }
}
