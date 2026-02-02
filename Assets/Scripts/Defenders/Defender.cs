using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Defender : MonoBehaviour
{
    [SerializeField] int hp;
    [SerializeField] int damage;
    private GameObject vard;
    private GameObject spawn_point;
    [SerializeField] private float speed;
    private float temp;
    private GameObject enemy;
    private float timer;
    private float damage_interval = 1f;

    void Start()
    {
        for(int i = 0;i< spawn_point.GetComponent<Sumon_defenders>().Defenders.Count;i++)
        {
            if(spawn_point.GetComponent<Sumon_defenders>().Defenders[i])
            {
                temp = spawn_point.GetComponent<Sumon_defenders>().Defenders.IndexOf(spawn_point.GetComponent<Sumon_defenders>().Defenders[i]) -1.5f;
            }
        }
    }
    public void Set_HP(int tm)
    {
        hp = tm;
    }
    public int Get_HP()
    {
        return (hp);
    }

    public int Set_HP()
    {
        return (hp);
    }
    public void Set_dmg(int dmg)
    {
        damage = dmg;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            enemy = other.gameObject;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemy = null;
        }
    }



    public void Set_temp(int tm)
    {
        temp = tm;
    }
    public void Set_spawn_point(GameObject sp)
    {
        spawn_point = sp;
    }
    public void Set_vard(GameObject vr)
    {
        vard = vr;
    }
    void Update()
    {
        if (vard != null)
        {
            gameObject.transform.LookAt(vard.transform.position + new Vector3(temp * 0.4f, 1.8f, temp * 0.4f));
            transform.position = Vector3.MoveTowards(transform.position, vard.transform.position + new Vector3( temp * 0.4f, 1.8f, temp * 0.4f), speed * Time.deltaTime);
        }
        if (hp <= 0)
        {
            spawn_point.GetComponent<Sumon_defenders>().Defenders.Remove(gameObject);
            spawn_point.GetComponent<Sumon_defenders>().number_of_defenders -= 1;
            Destroy(gameObject);
        }

        if (enemy != null)
        {
            timer += Time.deltaTime;
            if(timer >= damage_interval)
            {
                enemy.GetComponent<HP_and_Damage_Enemy>().Set_Hp(enemy.GetComponent<HP_and_Damage_Enemy>().Get_Hp() - damage);
                timer = 0f;
            }
        }
        if(spawn_point == null)
        {
            Destroy(gameObject);
        }
    }
}
