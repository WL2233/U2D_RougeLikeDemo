using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public abstract class Collect : MonoBehaviour
{
    public bool open = false;
    [SerializeField] private GameObject CollectText;
    public abstract void Effect();
    private void Start()
    {
        CollectText.SetActive(false);
    }

    protected virtual void Update()
    {
        if(open)
            Effect();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            CollectText.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            CollectText.SetActive(false);
        }
    }

}
