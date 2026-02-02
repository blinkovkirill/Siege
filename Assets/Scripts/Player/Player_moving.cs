using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_moving : MonoBehaviour
{
    private int x_vec = 0;
    private int z_vec = 0;
    
    private float speed = 6f;
    

    void Start()
    {

        
    }

    private void player_move_vector()
    {
        
        if (Input.GetKey(KeyCode.A))
        {
            x_vec = -1;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            x_vec = 1;
        }
        else
        {
            x_vec = 0;
        }
        if (Input.GetKey(KeyCode.S))
        {
            z_vec = -1;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            z_vec = 1;
        }
        else
        {
            z_vec = 0;
        }

        if (x_vec == 1)
        {
            gameObject.transform.Translate(speed * Time.deltaTime, 0, 0);
        }
        if (x_vec == -1)
        {
            gameObject.transform.Translate(-1*speed * Time.deltaTime, 0, 0);
        }
        if (z_vec == 1)
        {
            gameObject.transform.Translate(0, 0, speed * Time.deltaTime);
        }
        if (z_vec == -1)
        {
            gameObject.transform.Translate(0, 0, -1 * speed * Time.deltaTime);
        }
       

    }


    void Update()
    {
        player_move_vector();
    }
}
