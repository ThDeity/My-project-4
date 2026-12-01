using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class Weapon : MonoBehaviour
{
    [SerializeField] private float _damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IDamageble damageble))
            damageble.TakeDamage(_damage);
    }
}
