using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon_level : MonoBehaviour
{
   
    private void Start()
    {
        
    }

    public void Level_controller()
    {

        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.4f);

        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_number_proj(gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + 1);

        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.4f);

        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.4f);
        }

    }

    void Update()
    {
        if (Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.Sta = "колво снарядов: " + gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + " колво целей: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_number_enem()) + " интер/атак: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter());


            Tower_level_up.Desc = "Пехотная пушка" + "\n" + "Мощное орудие малой дистанции" + "\n" + "Радиус атаки <color=red>малый</color>, скорость атаки <color=yellow>средняя</color>, урон <color=yellow>средний</color>";
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 90;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 140;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 190;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 230;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() > 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = -1;
            Destroer_button.cost = 115;
        }
    }
}
