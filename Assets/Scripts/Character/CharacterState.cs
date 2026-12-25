public abstract class CharacterState : ICharacterState
{
    protected CharacterMovement _character;
    protected CharacterStateMachine StateMachine;

    protected CharacterState(CharacterMovement character,
        CharacterStateMachine stateMachine)
    {
        _character = character;
        StateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void TryDash() { }
    public virtual bool CanAct => true;
}