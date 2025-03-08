using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Agility", menuName = "Buff/Agility")]
public class AgilityBuff : Buff
{
    public override void Apply()
    {
        base.Apply();
        GameManager.instance.player.normalSpeed += amout;
    }
}
