
public class CakeInsectStateMachine
{
    public CakeInsectState currentState { get; private set; }

    public void Initialize(CakeInsectState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(CakeInsectState newState)
    {
        CakeInsectState previous = currentState;
        previous.Exit();
        currentState = newState;
        currentState.Enter();
    }
}
