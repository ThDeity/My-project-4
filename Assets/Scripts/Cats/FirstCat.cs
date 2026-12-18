using UnityEngine;

public class FirstCat : CharacterCombat
{
    protected Vector2 _direction;

    public override void SetInput(Vector2 input) => _direction = input;

    public override void SimpleAttack()
    {
        _animator.SetFloat("X", _direction.x);
        _animator.SetFloat("Y", _direction.y);

        _animator.Play("SimpleAttack");
    }

    public override void Attack()
    {
        throw new System.NotImplementedException();
    }

    public override void SetBlock()
    {
        throw new System.NotImplementedException();
    }

    public override void UltAttack()
    {
        throw new System.NotImplementedException();
    }
}
