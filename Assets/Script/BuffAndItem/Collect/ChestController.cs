using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestController : Collect
{
    private Animator anim;
    private AnimatorStateInfo info;
    [SerializeField]private GameObject portal;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    protected override void Update()
    {
        base.Update();
        info = anim.GetCurrentAnimatorStateInfo(0);
    }
    public override void Effect()
    {
        anim.SetTrigger("Open");

        if (info.normalizedTime >= 0.9f)
        {
            UIManager.instance.buff.SetActive(true);
            GameObject newChest = Instantiate(portal);
            newChest.transform.position = transform.position;
            Destroy(gameObject);
        }
    }
}
