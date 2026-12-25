using UnityEngine;

public class NormalState : CharacterState
{
    public NormalState(CharacterMovement character,
        CharacterStateMachine stateMachine)
        : base(character, stateMachine)
    {
    }

    public override void FixedUpdate()
    {
        _character.rigidbody2D.linearVelocity = new Vector2
            (_character.MoveInput.normalized.x * _character.Speed,
            _character.rigidbody2D.linearVelocity.y);
    }

    public override void TryDash()
    {
        if (_character.TryConsumeStamina(1))
            StateMachine.ChangeState(new DashState(_character, StateMachine));
    }
}