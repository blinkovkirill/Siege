using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class Spawn_enemys : MonoBehaviour
{

    [SerializeField] List<GameObject> enemys = new List<GameObject>();
    private GameObject enemy = null;
    private float spawn_interval = 15f;
    private float timer;
    private int wave = 1;
    public static int number_of_spavners = 0;
    private int temp = 0;
   
    void Start()
    {
        number_of_spavners += 1;
        spawn_interval = 20f;
        wave = 1;
    }

    private void create_enemys()
    {
        float rand = Random.Range(0.2f, 4);
        int ran = Random.Range(0, 1000);
        if (ran <= 300)
        {
            enemy = Instantiate(enemys[0]);
        }
        else if (ran <= 600)
        {
            enemy = Instantiate(enemys[1]);
        }
        else if (ran <= 700)
        {
            if (wave >= 3)
            {
                enemy = Instantiate(enemys[2]);
            }
            else
            {
                enemy = Instantiate(enemys[0]);

            }
        }
        else if (ran <= 800)
        {
            if (wave >= 4)
            {
                enemy = Instantiate(enemys[3]);
            }
            else
            {
                enemy = Instantiate(enemys[1]);

            }

        }
        else if (ran <= 900)
        {
            if (wave >= 5)
            {
                enemy = Instantiate(enemys[4]);
            }
            else
            {
                enemy = Instantiate(enemys[1]);

            }

        }
        else
        {
            enemy = Instantiate(enemys[1]);
        }

            enemy.transform.position = gameObject.transform.position;
        spawn_interval = rand;


    }

    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawn_interval)
        {
            Difficulty();
            
            temp ++ ;
            timer = 0;
        }
        if (temp == 60/(number_of_spavners * 3))
        {
            wave++;
            temp = 0;
            spawn_interval = 20f;
        }

    }

    private void Difficulty()
    {
        if(wave == 1)
        {
            create_enemys();
        }
        else if(wave == 2)
        {
            create_enemys();
            create_enemys();
        }
        else if(wave == 3)
        {
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 4)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 5)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 6)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 7)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 8)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 9)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 10)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 11)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else if (wave == 11)
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
        else
        {
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
            create_enemys();
        }
    }
}
