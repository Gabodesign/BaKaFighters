public interface IState
{
    void Enter();
    void Update();
    void Exit();
    bool CanTakeDamage { get; }
}
