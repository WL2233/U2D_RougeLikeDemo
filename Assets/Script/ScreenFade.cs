using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenFade : MonoBehaviour
{
    public static ScreenFade instance;
    private CanvasGroup fadeCanvasGroup;
    public float fadeDuration;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else if(instance != null)
            Destroy(gameObject);

        fadeCanvasGroup = GetComponentInChildren<CanvasGroup>();

        DontDestroyOnLoad(gameObject);
    }
    public IEnumerator FadeIn()
    {
        yield return StartCoroutine(Fade(0, fadeCanvasGroup));
        fadeCanvasGroup.gameObject.SetActive(false);
    }
    public IEnumerator FadeOut()
    {
        fadeCanvasGroup.gameObject.SetActive(true);
        yield return StartCoroutine(Fade(1, fadeCanvasGroup));
    }
    public IEnumerator Fade(float finalAlpha, CanvasGroup canvasGroup)
    {
        yield return canvasGroup.DOFade(finalAlpha, fadeDuration).WaitForCompletion();  
    }
}
