using UnityEngine;

public class KnockbackState : CharacterState
{
    private float _timer;

    public KnockbackState(CharacterMovement character,
        CharacterStateMachine stateMachine, float duration) : base(character, stateMachine)
    {
        _timer = duration;
    }

    public override void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
            StateMachine.ChangeState(new NormalState(_character, StateMachine));
    }

    public override bool CanAct => false;
}
