using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Baner_men : MonoBehaviour
{
    private float speed_bust = 0.5f;
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<enemy_mooving>().Set_speed_bust(speed_bust);
            
        }   
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<enemy_mooving>().Set_speed_bust(0);
        }
    }


    private void Update()
    {
        
    }
}
