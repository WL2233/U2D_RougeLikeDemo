using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Room : MonoBehaviour
{
    public GameObject doorLeft,doorRight,doorUp,doorDown;
    public bool isLeft, isRight, isUp, isDown;
    public int doorNum;
    public int stepToStart;
    [SerializeField] private Text stepText;
    private void Start()
    {
        //doorLeft.SetActive(isLeft);
        //doorRight.SetActive(isRight);
        //doorUp.SetActive(isUp);
        //doorDown.SetActive(isDown);
        doorLeft.SetActive(false);
        doorRight.SetActive(false);
        doorUp.SetActive(false);
        doorDown.SetActive(false);
    }
    public void UpdataRoom()
    {
        stepToStart = (int)(Mathf.Abs(transform.position.x / 18) + Mathf.Abs(transform.position.y / 10));
        stepText.text = stepToStart.ToString();

        if (isLeft)
            doorNum++;
        if (isRight)
            doorNum++;
        if (isUp)
            doorNum++;
        if(isDown)
            doorNum++;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CameraController.instance.targetPositon = transform.position;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.GetComponent<Player>().isFighting)
            {
                doorLeft.SetActive(isLeft);
                doorRight.SetActive(isRight);
                doorUp.SetActive(isUp);
                doorDown.SetActive(isDown);
            }
            else
            {
                doorLeft.SetActive(false);
                doorRight.SetActive(false);
                doorUp.SetActive(false);
                doorDown.SetActive(false);
            }
        }

    }
}
