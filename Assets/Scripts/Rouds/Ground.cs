using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ground : MonoBehaviour
{
    private bool temp = false;

    void Start()
    {
        
    }

    public bool Get_temp()
    {
        return (temp);
    }

    public void Set_temp(bool tm)
    {
        temp = tm;
    }

    void Update()
    {
        
    }
}
