using UnityEngine;

[RequireComponent(typeof(Animator))]
public abstract class CharacterCombat : MonoBehaviour
{
    protected Vector2 _direction;
    [SerializeField] private Animator _animator;

    protected Animator Animator => _animator;

    protected virtual void Awake()
    {
        if (_animator ==  null)
            _animator = GetComponent<Animator>();
    }

    protected Vector2 ChangeDirection()
    {
        if (Mathf.Abs(_direction.x) >= Mathf.Abs(_direction.y))
            return new Vector2(Mathf.Sign(_direction.x), 0);
        
        return new Vector2(0, Mathf.Sign(_direction.y));
    }

    public virtual void SetInput(Vector2 input){
        if (input.sqrMagnitude > 0.01f)
            _direction = input.normalized;
    }

    protected void SetAttackDirection()
    {
        Vector2 direction = ChangeDirection();

        Animator.SetFloat("X", direction.x);
        Animator.SetFloat("Y", direction.y);
    }

    public abstract void SimpleAttack();

    public abstract void Attack();

    public abstract void UltAttack();

    public abstract void SetBlock();
}