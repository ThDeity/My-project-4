using UnityEngine;

[RequireComponent(typeof(Animator))]
public abstract class CharacterCombat : MonoBehaviour
{
    protected Vector2 _direction;
    protected Animator _animator;

    protected virtual void Start()
    {
        _animator = GetComponent<Animator>();
    }

    protected Vector2 ChangeDirection()
    {
        if (Mathf.Abs(_direction.x) >= Mathf.Abs(_direction.y))
            return new Vector2(Mathf.Sign(_direction.x), 0);
        else
            return new Vector2(0, Mathf.Sign(_direction.y));
    }

    public virtual void SetInput(Vector2 input) => _direction = input;

    public abstract void SimpleAttack();

    public abstract void Attack();

    public abstract void UltAttack();

    public abstract void SetBlock();
}