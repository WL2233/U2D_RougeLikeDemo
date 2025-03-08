using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum FlyStateType
{
    Idle, Awak, Chase, Attack, Hurt, Death
}

public class EnemyFly : Enemy
{
    private IState currentState;
    private Dictionary<FlyStateType, IState> states = new Dictionary<FlyStateType, IState>();

    public void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        enemyCollider = GetComponent<Collider2D>();

        states.Add(FlyStateType.Idle, new FlyIdleState(this));
        states.Add(FlyStateType.Awak, new FlyAwakState(this));
        states.Add(FlyStateType.Chase, new FlyChaseState(this));
        states.Add(FlyStateType.Attack, new FlyAttackState(this));
        states.Add(FlyStateType.Hurt, new FlyHurtState(this));
        states.Add(FlyStateType.Death, new FlyDieState(this));

        TransitionState(FlyStateType.Idle);
    }
    public void TransitionState(FlyStateType type)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        currentState = states[type];
        currentState.OnEnter();
    }
    private void Update()
    {
        currentState.OnUpdate();
    }
    private void FixedUpdate()
    {
        currentState.OnFixedUpdate();
    }
    public void EnemyFlyDie()
    {
        TransitionState(FlyStateType.Death);
    }

}
