using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RomdonBuffButton : MonoBehaviour
{
    public int buffNum = 3;
    public List<Transform> children = new List<Transform>();
    private void OnEnable()
    {
        foreach (Transform child in children)
            child.gameObject.SetActive(false);

        ActivateRandomChildren();
    }
    private void ActivateRandomChildren()
    {
        // 使用Fisher-Yates洗牌算法打乱子物体列表
        for (int i = children.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Transform temp = children[i];
            children[i] = children[j];
            children[j] = temp;
        }

        // 激活前numberOfObjectsToActivate个子物体
        for (int i = 0; i < buffNum; i++)
        {
            children[i].gameObject.SetActive(true);
        }
        
    }

    }
