using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Rotate_projectile : MonoBehaviour
{
    
    void Start()
    {
        
    }

   
    void Update()
    {
        if(gameObject.GetComponent<Damage_and_mooving_projectile>().Get_enemy() != null)
        {
            gameObject.transform.LookAt(gameObject.GetComponent<Damage_and_mooving_projectile>().Get_enemy().transform);
            
        }
    }
}
