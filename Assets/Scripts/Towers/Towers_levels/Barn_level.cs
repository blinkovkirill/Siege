using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barn_level : MonoBehaviour
{
    private int level_of_tower = 0;
    void Start()
    {

    }

    public void Set_level(int lev)
    {
        level_of_tower = lev;
    }

    public int Get_level()
    {
        return (level_of_tower);
    }
    
    public void Level_controller()
    {

        if (level_of_tower == 0)
        {

            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Sumon_defenders>().Set_spawn_inter(gameObject.GetComponent<Sumon_defenders>().Get_spawn_inter() - 0.3f);
        }
        if (level_of_tower == 1)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Sumon_defenders>().Set_spawn_inter(gameObject.GetComponent<Sumon_defenders>().Get_spawn_inter() - 0.3f);

        }
        if (level_of_tower == 2)
        {


            gameObject.GetComponent<Sumon_defenders>().Set_spawn_inter(gameObject.GetComponent<Sumon_defenders>().Get_spawn_inter() - 0.3f);
        }
        if (level_of_tower == 3)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);

            gameObject.GetComponent<Sumon_defenders>().Set_spawn_inter(gameObject.GetComponent<Sumon_defenders>().Get_spawn_inter() - 0.3f);
        }

    }
    void Update()
    {
        if (Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.Sta = "интер/cпавна: " + Convert.ToString(gameObject.GetComponent<Sumon_defenders>().Get_spawn_inter());

            Tower_level_up.Desc = "Сарай" + "\n" + "<color=green>Создает толпу крестьян</color>";
        }
        if (level_of_tower == 0 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 120;
        }
        if (level_of_tower == 1 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 180;
        }
        if (level_of_tower == 2 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 240;
        }
        if (level_of_tower == 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 300;
        }
        if (level_of_tower > 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Destroer_button.cost = 150;
            Tower_level_up.cost = -1;
        }
    }
}
