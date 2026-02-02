using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Defend_tower_level : MonoBehaviour
{
    
    void Start()
    {
        
    }

   
    public void Level_controller()
    {
       
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0)
        {
            
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
            gameObject.GetComponent<Enemy_detecting>().Set_number_proj(gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + 1);
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.1f);
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_number_proj(gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + 1);
            gameObject.GetComponent<Enemy_detecting>().Set_number_enem(gameObject.GetComponent<Enemy_detecting>().Get_number_enem() + 1);
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3)
        {
            gameObject.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);

            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.1f);
        }

    }

    void Update()
    {
        if(Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.Sta = "колво снарядов: " + gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + " колво целей: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_number_enem()) + " интер/атак: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter());


            Tower_level_up.Desc = "Защитная башня" + "\n" + "Дешевое и универсальное защитное сооружение " + "\n" + "Радиус атаки <color=yellow>средний</color>, скорость атаки <color=green>высокая</color>, урон <color=red>малый</color>";
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 45;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 90;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 140;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 190;
        }
        if(gameObject.GetComponent<Enemy_detecting>().Get_level() > 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Destroer_button.cost = 95;
            Tower_level_up.cost = -1;
        }
    }
}
