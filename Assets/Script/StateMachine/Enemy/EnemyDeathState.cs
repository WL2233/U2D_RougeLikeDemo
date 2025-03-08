using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// µ–»ÀÀ¿Õˆ◊¥Ã¨
/// </summary>
public class EnemyDeathState : IState
{
    Enemy enemy;
    public EnemyDeathState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Die");
        enemy.rb.velocity = Vector3.zero;
        enemy.enemyCollider.enabled = false;
        GameManager.instance.player.isFighting = false;
    }

    public void OnExit()
    {

    }

    public void OnFixedUpdate()
    {

    }

    public void OnUpdate()
    {

    }
}
