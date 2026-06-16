using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStateMachine
{
    public EnemyState currentState { get; private set; }

    public void Initialize(EnemyState _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }

    public void ChangeState(EnemyState _newState)
    {
        EnemyState previous = currentState;//previous  adj.以前的
        previous.Exit();
        currentState = _newState;
        currentState.Enter();
    }
}
