using UnityEngine;

[RequireComponent(typeof(Animator))]
public abstract class CharacterCombat : MonoBehaviour
{
    protected Animator _animator;

    protected virtual void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public abstract void SetInput(Vector2 input);

    public abstract void SimpleAttack();

    public abstract void Attack();

    public abstract void UltAttack();

    public abstract void SetBlock();
}