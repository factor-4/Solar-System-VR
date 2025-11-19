using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spin : MonoBehaviour
{

    public Transform target;
    public int speed;
    void Update()
    {
       transform.RotateAround(target.transform.position, target.transform.up, speed * Time.deltaTime);
       transform.Rotate(Vector3.up* Time.deltaTime, 1f, Space.World);

    }
}
