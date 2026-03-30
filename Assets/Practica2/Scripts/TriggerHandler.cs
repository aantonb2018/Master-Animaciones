using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerHandler : MonoBehaviour
{
    public DoorController door;
    public int idx;

    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            door.SetAnimation(idx);
        }
    }
}
