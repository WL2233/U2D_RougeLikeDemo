using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float speed = 25;
    public static CameraController instance;
    public Vector3 targetPositon;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, 
            new Vector3(targetPositon.x, targetPositon.y, transform.position.z), speed * Time.deltaTime);
    }

}
