using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public GameObject destroyVFX;//ÆÆ»µÌØÐ§
    private PickUpSpawner pickUpSpawner;
    private void Awake()
    {
        pickUpSpawner = GetComponent<PickUpSpawner>();
    }
    public void DestroyObject()
    {
        if (destroyVFX != null)
        { 
            Instantiate(destroyVFX, transform.position, transform.rotation);
        }
        pickUpSpawner.DropItems();

        Destroy(gameObject);
    }
}
