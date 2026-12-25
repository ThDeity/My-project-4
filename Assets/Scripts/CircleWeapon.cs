using UnityEngine;

public class CircleWeapon : Weapon
{
    [SerializeField] protected float _radius;
    [SerializeField] protected LayerMask obstacleLayer;
    [SerializeField] protected Transform _circleCenter;

    public void AttackCircle()
    {
        int hitCount = Physics2D.OverlapCircle(_circleCenter.position, _radius, _enemyFilter, _hitResults);

        IDamageable enemy = null;
        IBlockable block = null;
        Transform enemyTransform = null;

        for (int i = 0; i < hitCount; i++)
        {
            if (_hitResults[i].isTrigger)
                continue;

            IBlockable blockable = _hitResults[i].GetComponent(typeof(IBlockable)) as IBlockable;
            if (blockable != null)
                block = blockable;

            if (_hitResults[i].gameObject != gameObject && _hitResults[i].TryGetComponent(out IDamageable damageble))
            {
                enemy = damageble;
                enemyTransform = _hitResults[i].transform;
            }
        }

        if (enemy == null)
            return;

        RaycastHit2D hit = Physics2D.Linecast(_circleCenter.position, enemyTransform.position, obstacleLayer);
        if (hit.collider == null && enemy != null && enemy != GetComponent<IDamageable>())
            enemy.TakeDamage(_damage);
        else if (block != null)
            block.OnBlock(_movement, _rb);
    }

    protected override void OnDrawGizmosSelected()
    {
        if (_circleCenter != null)
            Gizmos.DrawWireSphere(_circleCenter.position, _radius);

        if (_attackPoints[_currentIndex] == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_attackPoints[_currentIndex].position, _attackBoxSize);
    }
}
