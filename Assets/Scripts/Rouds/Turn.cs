using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turn : MonoBehaviour
{
    [SerializeField] float Angle;
    [SerializeField] float Angle_1;
    [SerializeField] float Angle_2;
    [SerializeField] int number_of_angle;
    
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        
        if(collision.CompareTag("Enemy"))
        {
            int ran = UnityEngine.Random.Range(0, number_of_angle);
            if (ran == 0)
            {
                collision.transform.rotation = Quaternion.Euler(0, Angle, 0);
            }
            else if (ran == 1)
            {
                collision.transform.rotation = Quaternion.Euler(0, Angle_1, 0);

            }
            else
            {
                collision.transform.rotation = Quaternion.Euler(0, Angle_2, 0);

            }
        }
    }
    void Update()
    {
        
    }
}
