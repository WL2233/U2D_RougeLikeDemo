using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance { get; private set; }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);//加载场景时告诉引擎，不要销毁对象
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene("Main");
    }

    //异步加载场景
    public IEnumerator TransitionCoroutine(string name)
    {
        //保存数据
        GameManager.instance.SaveData();
        //淡出场景
        yield return StartCoroutine(ScreenFade.instance.FadeOut());

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(name);
        yield return asyncLoad;
        //加载数据
        GameManager.instance.LoadDate();
        //淡入场景
        yield return StartCoroutine(ScreenFade.instance.FadeIn());
    }
}
