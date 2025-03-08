using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 生成道具
/// </summary>
public class PickUpSpawner : MonoBehaviour
{
    public PropPrefab[] propPrefabs;//存储不同的掉落道具
    //实例化物品
    public void DropItems()
    {
        foreach (var propPrefab in propPrefabs)
        {
            if (Random.Range(0, 100) <= propPrefab.dropPercentage)
            {
                for (int i = 0; i < propPrefab.amount; i++)
                { 
                    GameObject newProp = Instantiate(propPrefab.prefab, transform.position, Quaternion.identity);
                    newProp.GetComponent<PickUp>().RandomVelocity();
                }
            }
        }
    }
}

[System.Serializable]//没有继承MonoBehaviour,加上之后可以在编辑器中显示
public class PropPrefab
{ 
    public GameObject prefab;//道具预制体
    [Range(0, 100)] public float dropPercentage;//掉落概率
    public int amount;//掉落数量
}
