using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Íæ¼ÒËÀÍö×´Ì¬
/// </summary>
public class PlayerDeathState : IState
{
    Player player;
    public PlayerDeathState(Player player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        player.anim.SetBool("IsDie", player.isDead);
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
