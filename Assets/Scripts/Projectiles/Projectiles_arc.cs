using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectiles_arc : MonoBehaviour
{
    [SerializeField] int damage = 25;
    [SerializeField] private float height = 2f;
    [SerializeField] private float speed = 2f;
    private Vector3 start_pos;
    private float progress = 0f;
    private GameObject enemy;
    private Vector3 temp;
    private GameObject temp_en;
    void Start()
    {
        start_pos = gameObject.transform.position;
        temp = enemy.transform.position;
        
    }


    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<HP_and_Damage_Enemy>().Set_Hp(collision.GetComponent<HP_and_Damage_Enemy>().Get_Hp() - damage);
            Destroy(gameObject);
        }
    }


    public void Set_enemy(GameObject en)
    {
        enemy = en;
    }

    public GameObject Get_enemy()
    {
        return (enemy);
    }

    void Update()
    {
        

       

        progress += Time.deltaTime * speed;
        progress = Mathf.Clamp01(progress); 
        if(enemy == null)
        {
            Vector3 currentPos = Vector3.Lerp(start_pos, temp, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * height;
            transform.position = currentPos;
        }

        if (enemy != null)
        {
           
            Vector3 currentPos = Vector3.Lerp(start_pos,enemy.transform.position, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * height;

            transform.position = currentPos;
        }
        if (progress >= 1)
        {
            Destroy(gameObject);
        }
    }
}
