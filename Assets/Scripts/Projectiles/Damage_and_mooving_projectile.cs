using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Damage_and_mooving_projectile : MonoBehaviour
{
    [SerializeField] private int damage = 5;
    private GameObject enemy;
    [SerializeField] private float speed = 10f;
   
    void Start()
    {
        
    }

    public void Set_enemy(GameObject en)
    {
        enemy = en;
    }

    public GameObject Get_enemy()
    {
        return (enemy);
    } 

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            collision.GetComponent<HP_and_Damage_Enemy>().Set_Hp(collision.GetComponent<HP_and_Damage_Enemy>().Get_Hp() - damage);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if(enemy != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemy.transform.position, speed * Time.deltaTime);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
