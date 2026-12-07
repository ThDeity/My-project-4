using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class Weapon : MonoBehaviour
{
    [SerializeField] protected float _damage;

    [SerializeField] private Vector2 _attackBoxSize = new Vector2(1.5f, 1f);
    [SerializeField] private ContactFilter2D _enemyFilter;
    public Transform attackPoint;

    protected const string _blocksTag = "Block", _playersTag = "Player";

    protected readonly Collider2D[] _hitResults = new Collider2D[10];

    public void AttackBox()
    {
        Debug.Log("hi");
        int hitCount = Physics2D.OverlapBox(attackPoint.position, _attackBoxSize, 0f, _enemyFilter, _hitResults);
        IDamageble enemy = null;
        for (int i = 0; i < hitCount; i++)
        {
            if (_hitResults[i].tag == _blocksTag)
                return;

            if (_hitResults[i].TryGetComponent(out IDamageble damageble))
                enemy = damageble;
        }

        Debug.Log("hi2");
        Debug.Log(hitCount);

        if (enemy != null)
            enemy.TakeDamage(_damage);
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, _attackBoxSize);
    }
}
