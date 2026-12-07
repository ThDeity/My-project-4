using UnityEngine;

public class FirstCat : CharacterCombat
{
    private Vector2 _direction;

    public override void SetInput(Vector2 input) => _direction = input;

    private Vector2 ChangeDirection()
    {
        if (Mathf.Abs(_direction.x) >= Mathf.Abs(_direction.y))
            return new Vector2(Mathf.Sign(_direction.x), 0);
        else
            return new Vector2(0, Mathf.Sign(_direction.y));
    }

    public override void SimpleAttack()
    {
        var dir = ChangeDirection();

        _animator.SetFloat("X", dir.x);
        _animator.SetFloat("Y", dir.y);

        _animator.Play("SimpleAttack");
    }

    public override void Attack()
    {
        throw new System.NotImplementedException();
    }

    public override void SetBlock()
    {
        var dir = ChangeDirection();

        _animator.SetFloat("X", dir.x);
        _animator.SetFloat("Y", dir.y);

        _animator.Play("Block");
    }

    public override void UltAttack()
    {
        throw new System.NotImplementedException();
    }
}
