using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallMap : MonoBehaviour
{
    GameObject wallSprite;
    private void OnEnable()
    {
        wallSprite = transform.parent.GetChild(0).gameObject;
        wallSprite.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Player>() != null)
            wallSprite.SetActive(true);
    }
}
