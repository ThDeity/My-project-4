public class CharacterStateMachine
{
    public ICharacterState ÑurrentState { get; private set; }

    public void Initialize(ICharacterState startingState)
    {
        ÑurrentState = startingState;
        ÑurrentState.Enter();
    }

    public void ChangeState(ICharacterState newState)
    {
        if (newState == null || newState == ÑurrentState)
            return;

        ÑurrentState?.Exit();

        ÑurrentState = newState;
        ÑurrentState.Enter();
    }

    public void Update() => ÑurrentState?.Update();

    public void FixedUpdate() => ÑurrentState?.FixedUpdate();
}
