using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator _anim;
    private int state = -1;
    
    public void SetAnimation(int idx)
    {
        if(state != -1)
        {
            idx = -1;
        }
        state = idx;
        _anim.SetInteger("Idx", idx);
    }
}
