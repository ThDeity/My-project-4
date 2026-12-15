using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] protected float _speed, _lifetime, _damage, _a;
    protected GameObject _owner;

    protected virtual void Start() => Destroy(gameObject, _lifetime);

    public virtual void SetOwner(GameObject owner)
    {
        _owner = owner;
    }

    protected virtual void Update()
    {
        transform.Translate(Vector2.right * _speed * Time.deltaTime);
        _speed += _a * Time.deltaTime;
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (_owner != collision.gameObject && collision.TryGetComponent(out IDamageble enemy))
        {
            enemy.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
