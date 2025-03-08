using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalContoller : Collect
{
    [SerializeField] string sceneName;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);//加载场景时告诉引擎，不要销毁对象
    }
    public override void Effect()
    {
        if (SceneLoader.instance != null)
        {
            StartCoroutine(SceneLoader.instance.TransitionCoroutine(sceneName));
            open = false;
        }
    }
}
