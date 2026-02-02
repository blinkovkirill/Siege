using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HP_and_Damage_Enemy : MonoBehaviour
{
    [SerializeField] int cost;
    [SerializeField] int HP;
    [SerializeField] int damage;
    private GameObject enemy;
    private float timer;
    private float damage_interval = 1f;

    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Defender"))
        {
            enemy = other.gameObject;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Defender"))
        {
            enemy = null;
        }
    }

    public void Set_Hp(int hp)
    {
        HP = hp;
    }

    public int Get_Hp()
    {
        return (HP);
    }

    void Update()
    {
        if(HP <= 0)
        {
            coin_number.Set_coins(coin_number.Get_coins() + cost);
            Destroy(gameObject);
            
        }
        if (enemy != null)
        {
            gameObject.GetComponent<enemy_mooving>().Set_speed_bust(-(gameObject.GetComponent<enemy_mooving>().Get_speed()));
            timer += Time.deltaTime;
            if (timer >= damage_interval)
            {
                enemy.GetComponent<Defender>().Set_HP(enemy.GetComponent<Defender>().Get_HP() - damage);
                timer = 0f;

            }
        }
        else
        {
            gameObject.GetComponent<enemy_mooving>().Set_speed_bust(0);
        }
    }
}
