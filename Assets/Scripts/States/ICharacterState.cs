public interface ICharacterState
{
    void Enter();
    void Exit();
    void Update();
    void FixedUpdate();
    void TryDash();
    public virtual bool CanAct => true;
}