using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        
        if (collision.CompareTag("Enemy"))
        {
            Damage_base.Set_HP(Damage_base.Get_HP() - 1);
            Destroy(collision.gameObject);
        }

    }
    void Update()
    {
        
    }
}
