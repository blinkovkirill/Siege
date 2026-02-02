using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trebuchet_level : MonoBehaviour
{
    private void Start()
    {

    }

    public void Level_controller()
    {

        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Enemy_detecting>().Set_number_proj(gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + 1);
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.2f);
            gameObject.GetComponent<Enemy_detecting>().Set_number_enem(gameObject.GetComponent<Enemy_detecting>().Get_number_enem() + 1);

        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Enemy_detecting>().Set_number_enem(gameObject.GetComponent<Enemy_detecting>().Get_number_enem() + 1);

        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Enemy_detecting>().Set_spawn_inter(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter() - 0.2f);
        }

    }

    void Update()
    {
        if (Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.Sta = "колво снарядов: " + gameObject.GetComponent<Enemy_detecting>().Get_number_proj() + " колво целей: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_number_enem()) + " интер/атак: " + Convert.ToString(gameObject.GetComponent<Enemy_detecting>().Get_spawn_inter());


            Tower_level_up.Desc = "Требушет" + "\n" + "Дорогое,медленное но смертоносное орудие" + "\n" + "Радиус атаки <color=green>большой</color>, скорость атаки <color=red>низкая</color>, урон <color=green>высокий</color>";
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 0 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 200;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 1 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 300;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 2 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 375;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() == 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 420;
        }
        if (gameObject.GetComponent<Enemy_detecting>().Get_level() > 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Destroer_button.cost = 210;
            Tower_level_up.cost = -1;
        }
    }
}
