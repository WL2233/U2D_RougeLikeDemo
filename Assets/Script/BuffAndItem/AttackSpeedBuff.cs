using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Attack Speed", menuName = "Buff/Attack Speed")]
public class AttackSpeedBuff : Buff
{
    public override void Apply()
    {
        base.Apply();
        GameManager.instance.player.attackAnimSpeed += (float)(amout * 0.1);
    }
}
    

