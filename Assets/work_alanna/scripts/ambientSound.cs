using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ambientSound : MonoBehaviour
{
    public Collider Area;
    public GameObject Pigeon;
    

    // Update is called once per frame
    void Update()
    {
        Vector3 closetPoint = Area.ClosestPoint(Pigeon.transform.position);
        transform.position = closetPoint;
    }
}
