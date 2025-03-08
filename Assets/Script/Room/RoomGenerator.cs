using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RoomGenerator : MonoBehaviour
{
    public enum Direction { up, down, right, left }
    [Header("初始化房间")]
    [SerializeField] private GameObject roomPrefab;
    [SerializeField] private Transform generatorPoint;
    [SerializeField] private LayerMask roomLayer;
    [SerializeField] private Color startColor, endColor;
    [SerializeField] private float xOffset;
    [SerializeField] private float yOffset;
    [SerializeField] private int roomNum;
    public WallType wallType;
    [Header("物品与敌人生成")]
    [SerializeField] private int itemCount = 10;
    [SerializeField] private int enemyCont = 4;
    private List<Room> rooms = new List<Room>();
    private GameObject endRoom;
    // Start is called before the first frame update
    void Start()
    {
        GenerateRoom();
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.J))
        //    SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    private void GenerateRoom()
    {
        for (int i = 0; i < roomNum; i++)
        {
            GameObject _newRom = Instantiate(roomPrefab, generatorPoint.position, Quaternion.identity);
            int randomCount = Random.Range(5, itemCount);
            for(int j = 0; j < randomCount; j++)//生成物品
                ItemGenerator.instance.GenerateItems(generatorPoint.position);

            for (int k = 0; k < enemyCont; k++)
                ItemGenerator.instance.GenerateEnemys(generatorPoint.position);

            _newRom.transform.SetParent(transform, false);
            rooms.Add(_newRom.GetComponent<Room>());
            ChangePos();
        }
        rooms[0].GetComponent<SpriteRenderer>().color = startColor;
        foreach (Room room in rooms)
        {
            //可以比较与原点的相对距离决定最终房间
            //if (room.transform.position.sqrMagnitude > endRoom.transform.position.sqrMagnitude)
            //{ 
            //    endRoom = room.gameObject;
            //}
            SetUpRoomDoor(room.transform, room);
        }
        FindEndRoom();
        endRoom.GetComponent<SpriteRenderer>().color = endColor;
        ItemGenerator.instance.GenerateCheset(endRoom.transform.position);
    }
    private void ChangePos()
    {
        do
        {
            Direction direction = (Direction)Random.Range(0, 4);

            switch (direction)
            {
                case Direction.up:
                    generatorPoint.position += new Vector3(0, yOffset);
                    break;
                case Direction.right:
                    generatorPoint.position += new Vector3(xOffset, 0);
                    break;
                case Direction.left:
                    generatorPoint.position += new Vector3(-xOffset, 0);
                    break;
                case Direction.down:
                    generatorPoint.position += new Vector3(0, -yOffset);
                    break;
            }
        }
        while (Physics2D.OverlapCircle(generatorPoint.position, 0.2f, roomLayer));//如果随机出来的方向上存在房间，则重新随机
    }

    private void SetUpRoomDoor(Transform checkPos, Room newRoom)
    {
        newRoom.isLeft = Physics2D.OverlapCircle(checkPos.position + new Vector3(-xOffset, 0), 0.2f, roomLayer);
        newRoom.isRight = Physics2D.OverlapCircle(checkPos.position + new Vector3(xOffset, 0), 0.2f, roomLayer);
        newRoom.isUp = Physics2D.OverlapCircle(checkPos.position + new Vector3(0, yOffset), 0.2f, roomLayer);
        newRoom.isDown = Physics2D.OverlapCircle(checkPos.position + new Vector3(0, -yOffset), 0.2f, roomLayer);

        newRoom.UpdataRoom();
        CheckDoorNumDir(checkPos, newRoom);
    }

    private void CheckDoorNumDir(Transform checkPos, Room newRoom)
    {
        switch (newRoom.doorNum)
        {
            case 1:
                if (newRoom.isUp)
                    Instantiate(wallType.singleUp, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isDown)
                    Instantiate(wallType.singleBottom, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isRight)
                    Instantiate(wallType.singleRight, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isLeft)
                    Instantiate(wallType.singleLeft, checkPos.position, Quaternion.identity, transform);
                break;
            case 2:
                if (newRoom.isLeft && newRoom.isUp)
                    Instantiate(wallType.doubleLU, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isUp && newRoom.isRight)
                    Instantiate(wallType.doubleUR, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isRight && newRoom.isDown)
                    Instantiate(wallType.doubleRB, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isDown && newRoom.isLeft)
                    Instantiate(wallType.doubleLB, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isLeft && newRoom.isRight)
                    Instantiate(wallType.doubleLR, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isUp && newRoom.isDown)
                    Instantiate(wallType.doubleUB, checkPos.position, Quaternion.identity, transform);
                break;
            case 3:
                if (newRoom.isLeft && newRoom.isUp && newRoom.isRight)
                    Instantiate(wallType.trebleLUR, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isUp && newRoom.isRight && newRoom.isDown)
                    Instantiate(wallType.tribleURB, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isRight && newRoom.isDown && newRoom.isLeft)
                    Instantiate(wallType.tribleLRB, checkPos.position, Quaternion.identity, transform);
                if (newRoom.isDown && newRoom.isLeft && newRoom.isUp)
                    Instantiate(wallType.trebleLUB, checkPos.position, Quaternion.identity, transform);
                break;
            case 4:
                Instantiate(wallType.fourDoors, checkPos.position, Quaternion.identity, transform);
                break;

        }
    }

    private void FindEndRoom()
    {
        List<GameObject> farRoom = new List<GameObject>();
        List<GameObject> lessFarRoom = new List<GameObject>();
        List<GameObject> oneDoorRoom = new List<GameObject>();
        int maxStep = 0;
        //找到最大步数
        for (int i = 0; i < rooms.Count; i++)
        {
            if (maxStep < rooms[i].stepToStart)
                maxStep = rooms[i].stepToStart;
        }
        //找到最大步数与次大步数房间
        foreach (Room room in rooms)
        {
            if (room.stepToStart == maxStep)
                farRoom.Add(room.gameObject);

            if (room.stepToStart == maxStep - 1)
                lessFarRoom.Add(room.gameObject);
        }
        //找到单开门的房间
        for (int i = 0; i < farRoom.Count; i++)
        {
            if (farRoom[i].GetComponent<Room>().stepToStart == 1)
                oneDoorRoom.Add(farRoom[i].gameObject);

        }
        for (int i = 0; i < lessFarRoom.Count; i++)
        {
            if (lessFarRoom[i].GetComponent<Room>().stepToStart == 1)
                oneDoorRoom.Add(lessFarRoom[i].gameObject);
        }
        //找到最终房间
        if (oneDoorRoom.Count != 0)
            endRoom = oneDoorRoom[Random.Range(0, oneDoorRoom.Count)];
        else
            endRoom = farRoom[Random.Range(0, farRoom.Count)];
    }
}

[System.Serializable]
public class WallType
{
    public GameObject singleLeft, singleRight, singleUp, singleBottom,
           doubleLU, doubleLR, doubleLB, doubleUR, doubleUB, doubleRB,
           trebleLUR, trebleLUB, tribleURB, tribleLRB,
           fourDoors;
}
