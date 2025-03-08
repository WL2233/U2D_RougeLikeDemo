using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    [SerializeField]private GameObject[] itemPrefabs; // 存放所有可能的物品预制体
    [SerializeField]private GameObject[] enemyPrefabs;
    [SerializeField]private GameObject chest;
    [SerializeField]private Vector2 roomSize; // 存放每个房间的大小
    [SerializeField]private float generatePadding = 1f; // 生成物品时距离房间边界的最小距离
    public static ItemGenerator instance;

    private void Awake()
    {
        instance = this;
    }

    public void GenerateItems(Vector2 roomOffset)
    {
        Vector2 randomPos = GetValidRandomPosition(roomOffset);
        GameObject randomItem = GetRandomItem();
        Instantiate(randomItem, randomPos, Quaternion.identity, transform);
    }
    public void GenerateEnemys(Vector2 roomOffset)
    {
        Vector2 randomPos = GetValidRandomPosition(roomOffset);
        GameObject enemy = GetRandomEnemy();
        Instantiate(enemy, randomPos, Quaternion.identity, transform);
    }
    public void GenerateCheset(Vector2 roomOffset)
    {
        Vector2 randomPos = GetValidRandomPosition(roomOffset);
        Instantiate(chest, randomPos, Quaternion.identity, transform);
    }
    //得到随机位置
    Vector2 GetValidRandomPosition(Vector2 roomOffset)
    {
        Vector2 randomPos;
        bool isValid = false;
        do
        {
            randomPos = GetRandomPosition() + roomOffset;
            isValid = IsPositionValid(randomPos);
        } while (!isValid);

        return randomPos;
    }
    
    bool IsPositionValid(Vector2 position)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, generatePadding);
        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Item") || collider.CompareTag("Player") || collider.CompareTag("Enemy"))
            {
                return false; // 如果该位置周围有其他物品存在，则返回false
            }
        }
        return true;
    }

    Vector2 GetRandomPosition()
    {
        float x = Random.Range(-roomSize.x / 2f + generatePadding, roomSize.x / 2f - generatePadding);
        float y = Random.Range(-roomSize.y / 2f + generatePadding, roomSize.y / 2f - generatePadding);
        return new Vector2(x, y);
    }

    GameObject GetRandomItem()
    {
        int randomIndex = Random.Range(0, itemPrefabs.Length);
        return itemPrefabs[randomIndex];
    }
    GameObject GetRandomEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        return enemyPrefabs[randomIndex];
    }
}
