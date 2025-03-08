using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class TimeController : MonoBehaviour
{
    [Range(0f, 2f)] public float defaultTimeScale = 1;

    [Header("子弹时间")]
    [SerializeField, Range(0f, 2f)] private float bulletTimeScale;
    [SerializeField] private float timeRecoveryDuraion;
    private void Awake()
    {
        Time.timeScale = defaultTimeScale;
    }

    public void BulletTime()
    { 
        Time.timeScale = bulletTimeScale;
        StartCoroutine(nameof(TimeRecoverCoroutine));

    }
    IEnumerator TimeRecoverCoroutine()
    {
        float ratio = 0;
        while (ratio < 1f)
        {
            //unscaledDeltaTime表示上一帧与当前帧之间的时间间隔,不受不受游戏时间缩放的影响
            ratio += Time.unscaledDeltaTime / timeRecoveryDuraion;
            Time.timeScale = Mathf.Lerp(bulletTimeScale, defaultTimeScale, ratio);
            yield return null;//等待下一帧执行
        }
    }
}
