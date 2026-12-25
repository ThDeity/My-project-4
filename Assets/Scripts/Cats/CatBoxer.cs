using UnityEngine;

public class CatBoxer : BasicCharacterCombat
{
    [SerializeField] protected GameObject _glove;
    [SerializeField] protected Transform _point;
    [SerializeField] protected float _offset;

    public override void Attack() 
    {
        var dir = ChangeDirection();

        Animator.SetFloat("X", dir.x);
        Animator.SetFloat("Y", dir.y);

        Animator.Play("Attack");
    }

    public override void UltAttack()
    {
        var dir = ChangeDirection();

        Animator.SetFloat("X", dir.x);
        Animator.SetFloat("Y", dir.y);

        Animator.Play("Ult");
    }

    protected void CreateGlove()
    {
        float roatZ = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0f, 0f, roatZ + _offset);

        var glove = Instantiate(_glove, _point.position, rot).GetComponent<Bullet>();
        glove.SetOwner(gameObject);
    }
}
