using UnityEngine;

public class DashState : CharacterState
{
    private float _dashTimer;
    private Vector2 _dashDirection;

    public DashState(CharacterMovement character,
        CharacterStateMachine stateMachine)
        : base(character, stateMachine)
    {
    }

    public override void Enter()
    {
        _dashDirection = _character.transform.right;
        _dashTimer = _character.DashTime;
        _character.Animator.Play("Dash");
    }

    public override void Update()
    {
        _dashTimer -= Time.deltaTime;

        if (_dashTimer <= 0)
            StateMachine.ChangeState(new NormalState(_character, StateMachine));
    }

    public override void FixedUpdate() => _character.rigidbody2D.linearVelocity = _dashDirection * _character.DashSpeed;

    public override bool CanAct => false;
}
