using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.UI;
public abstract class Buff : ScriptableObject
{
    public Sprite buffIcon;
    public string buffName;
    [TextArea]
    public string description;
    public int cost;
    public int amout = 1;
    public virtual void Apply()
    {
        if (GameManager.instance.coinCount < cost)
        { 
            GameManager.instance.ShowText("½ð±Ò²»×ã£¡", GameManager.instance.player.transform.position, Color.yellow);
            return;
        }
            GameManager.instance.coinCount -= cost;
    }
}
