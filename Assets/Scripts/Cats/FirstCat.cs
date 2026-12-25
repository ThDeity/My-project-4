public class FirstCat : BasicCharacterCombat
{
    public override void Attack()
    {
        SetAttackDirection();
        Animator.Play("Attack");
    }

    public override void UltAttack()
    {
        SetAttackDirection();
        Animator.Play("Ult");
    }
}