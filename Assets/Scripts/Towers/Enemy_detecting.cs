using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Accessibility;

public class Enemy_detecting : MonoBehaviour
{
   
   
    [SerializeField] int radius;
    [SerializeField] GameObject projectile;

    private List<GameObject> enemys = new List<GameObject>();

    [SerializeField] private int number_of_enemys = 1;

    [SerializeField] float spawn_cooldown;
    private int temp_number;
    private GameObject new_projectile;

    [SerializeField] private float spawn_interval = 1f;

    [SerializeField] int number_of_projectiles = 1;

    private float timer = 0f;
    
    [SerializeField] private float spawn_point;

    private int level_of_tower = 0;
    void Start()
    {
       
       
      
    }

    public float Get_radius()
    {
        return(radius);
    }

    public int Get_number_proj()
    {
        return (number_of_projectiles);
    }

    public void Set_number_proj(int numb)
    {
        number_of_projectiles = numb;
    }

    public void Set_cooldown(float coold)
    {
        spawn_cooldown = coold;
    }

    public float Get_cooldown()
    {
        return (spawn_cooldown);
    }

    public void Set_number_enem(int enem)
    {
        number_of_enemys = enem;
    }

    public int Get_number_enem()
    {
        return (number_of_enemys);
    }

    public void Set_spawn_inter(float inter)
    {
        spawn_interval = inter;
    }

    public float Get_spawn_inter()
    {
        return (spawn_interval);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            enemys.Add(collision.gameObject);
        }
    }

    
    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            enemys.Remove(collision.gameObject);
        }
    }

    private void summon_projectile()
    {
        temp_number = number_of_enemys;
        enemys.RemoveAll(item => item == null);

        if (enemys.Count == 0)
        {
            return;
        }
        temp_number = Mathf.Min(number_of_enemys, enemys.Count);
        if (temp_number >= 0)
        {
            for (int i = 0; i < temp_number; i++)
            {
                Debug.Log(enemys.Count + "= колво врагов");
                if (enemys[i] != null) 
                {
                    
                    new_projectile = Instantiate(projectile);
                    new_projectile.transform.position = transform.position + new Vector3(0, spawn_point, 0);
                    if(new_projectile.GetComponent<Damage_and_mooving_projectile>() != null)
                    {
                        new_projectile.GetComponent<Damage_and_mooving_projectile>().Set_enemy(enemys[i]);

                    }
                    else
                    {
                        new_projectile.GetComponent<Projectiles_arc>().Set_enemy(enemys[i]);
                    }
                }
               
            }

        }
    }

    public void Set_level(int lev)
    {
        level_of_tower = lev;
    }

    public int Get_level()
    {
        return (level_of_tower);
    }

    public GameObject Get_enemys()
    {
        if (enemys.Count > 0)
        {
            return (enemys[0]);
        }
        return (null);
    }

    private void create_proj()
    {
        for(int i = 0 ; i < number_of_projectiles; i++)
        {
            Invoke("summon_projectile", spawn_cooldown * i);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (enemys.Count > 0)
        {
            if (timer >= spawn_interval)
            {
                timer = 0f;
                create_proj();
            }
        }

    }
}
