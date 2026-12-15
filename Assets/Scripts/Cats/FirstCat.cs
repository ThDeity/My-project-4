public class FirstCat : CharacterCombat
{
    public override void SimpleAttack()
    {
        var dir = ChangeDirection();

        _animator.SetFloat("X", dir.x);
        _animator.SetFloat("Y", dir.y);

        _animator.Play("SimpleAttack");
    }

    public override void SetBlock()
    {
        var dir = ChangeDirection();

        _animator.SetFloat("X", dir.x);
        _animator.SetFloat("Y", dir.y);

        _animator.Play("Block");
    }

    public override void Attack() { }

    public override void UltAttack() { }
}
