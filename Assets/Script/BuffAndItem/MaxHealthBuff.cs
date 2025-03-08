using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Max Health", menuName = "Buff/Max Health")]
public class MaxHealthBuff : Buff
{
    public override void Apply()
    {
        base.Apply();
        Player player = GameManager.instance.player;
        player.MaxHealth += amout;
        player.OnHealthUpdate?.Invoke(player.MaxHealth,player.CurrrentHealth);
    }
}
