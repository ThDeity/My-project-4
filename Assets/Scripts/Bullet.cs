using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] protected Vector2 _attackBoxSize = new Vector2(1.5f, 1f);
    [SerializeField] protected float _speed, _lifetime, _damage, _a;
    protected const string _blocksTag = "Block";
    protected GameObject _owner;
    protected ContactFilter2D _enemyFilter;

    protected virtual void Start() => Destroy(gameObject, _lifetime);

    public virtual void SetOwner(GameObject owner) => _owner = owner;

    protected virtual void Update()
    {
        transform.Translate(new Vector3(1, 0, 0) * _speed * Time.deltaTime);
        _speed += _a * Time.deltaTime;
    }

    protected readonly Collider2D[] _hitResults = new Collider2D[10];
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (_owner == collision.gameObject)
            return;

        int hitCount = Physics2D.OverlapBox(transform.position, _attackBoxSize, 0f, _enemyFilter, _hitResults);
        IDamageable enemy = null;
        GameObject obj = null;
        for (int i = 0; i < hitCount; i++)
        {
            if (_hitResults[i].tag == _blocksTag)
            {
                OnBlock();
                return;
            }

            if (_hitResults[i].gameObject != _owner && _hitResults[i].TryGetComponent(out IDamageable damageble))
            {
                enemy = damageble;
                obj = _hitResults[i].gameObject;
            }
        }

        if (enemy != null && enemy != GetComponent<IDamageable>())
            OnHit(enemy, obj);
    }

    protected virtual void OnBlock() => Destroy(gameObject);

    protected virtual void OnHit(IDamageable enemy, GameObject obj)
    {
        enemy.TakeDamage(_damage);
        Destroy(gameObject);
    }

    protected void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, _attackBoxSize);
    }
}
