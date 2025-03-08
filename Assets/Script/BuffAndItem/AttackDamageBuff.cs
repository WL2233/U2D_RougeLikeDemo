using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Attack Damage", menuName = "Buff/Attack Damage")]
public class AttackDamageBuff : Buff
{
    public override void Apply()
    {
        base.Apply();
        GameManager.instance.player.meleeAttackDamage += amout;
    }
}
