using UnityEngine;

public class CatBoxer : FirstCat
{
    [SerializeField] protected GameObject _glove;
    [SerializeField] protected float _offset;

    public override void Attack() 
    {
        Debug.Log("fdsfs");

        var dir = ChangeDirection();

        _animator.SetFloat("X", dir.x);
        _animator.SetFloat("Y", dir.y);

        _animator.Play("Attack");
    }

    protected void CreateGlove()
    {
        float roatZ = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0f, 0f, roatZ + _offset);

        var glove = Instantiate(_glove, transform.position, rot).GetComponent<Bullet>();
        glove.SetOwner(gameObject);
    }
}
