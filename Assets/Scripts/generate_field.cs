using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class generate_field : MonoBehaviour
{
    [SerializeField] GameObject spawner;
    [SerializeField] List<GameObject> grounds = new List<GameObject>();
    private int[,] seed = new int[10,10];
    private float pos_x = 0;
    private float pos_z = 0;
    void Start()
    {
        Spawn_enemys.number_of_spavners = 0;
        generate_seed();
        Write_seed();
        create_ground();
    }
    private void create_ground()
    {
       GameObject Spawn = null;
       GameObject Ground = null;
       for (int i = 9; i >= 0; i--)
       {
            pos_x = 0f;
            for (int j = 0;j <= 10;j++)
            {
               
                Ground = Instantiate(grounds[seed[i,j]]);
               
                Ground.transform.position = new Vector3(pos_x, 10, pos_z);
                if (seed[0,j] != 1 && i == 0)
                {
                    Spawn = Instantiate(spawner);
                    Spawn.transform.position = new Vector3(pos_x, 11.8f, pos_z);
                }
                pos_x += 2f;
            }
            
            pos_z += 2f;
       }
    }

    private void generate_seed()
    {
        int[,] seed_1 = { {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,9,2,2,4,2,2,12,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,0,1,1,1,1,1}, };

        int[,] seed_2 = { {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,0,1,1,1,1,1}, };

        int[,] seed_3 = { {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,3,1,1,3,1,1,3,1,1},
                          {1,1,9,2,2,0,2,2,12,1,1}, };

        int[,] seed_4 = { {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,10,2,2,8,2,2,11,1,1},
                          {1,1,3,1,1,1,1,1,3,1,1},
                          {1,1,3,1,1,1,1,1,3,1,1},
                          {1,1,3,1,1,1,1,1,3,1,1},
                          {1,1,3,1,1,1,1,1,3,1,1},
                          {1,1,9,2,2,6,2,2,12,1,1},
                          {1,1,1,1,1,3,1,1,1,1,1},
                          {1,1,1,1,1,0,1,1,1,1,1}, };
        int ran = UnityEngine.Random.Range(0, 4);
        if(ran == 0)
        {
            seed = seed_1;
        }
        else if (ran == 1)
        {
            seed = seed_2;
        }
        else if (ran == 2)
        {
            seed = seed_3;
        }
        else if (ran == 3)
        {
            seed = seed_4;
        }
    }
   
    public int[,] Get_seed()
    {
        return (seed);
    }

   

    private void Write_seed()
    {
        string matr = null;
        for(int i = 0;i <= 9;i++)
        {
            for (int j = 0; j <= 9; j++)
            {
                matr += Convert.ToString(seed[i, j]) + "  ";
            }
            matr += "\n";

        }
        Debug.Log(matr);
    }
    void Update()
    {
        
    }
}
