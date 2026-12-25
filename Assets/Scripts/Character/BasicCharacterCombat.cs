public abstract class BasicCharacterCombat : CharacterCombat
{
    public override void SimpleAttack()
    {
        SetAttackDirection();
        Animator.Play("SimpleAttack");
    }

    public override void SetBlock()
    {
        SetAttackDirection();
        Animator.Play("Block");
    }
}