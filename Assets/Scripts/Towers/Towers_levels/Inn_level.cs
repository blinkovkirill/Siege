using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inn_level : MonoBehaviour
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
            gameObject.GetComponent<Sumon_coins>().Set_spawn_inter(gameObject.GetComponent<Sumon_coins>().Get_spawn_inter() - 0.7f);
        }
        if (level_of_tower == 1)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);
            gameObject.GetComponent<Sumon_coins>().Set_spawn_inter(gameObject.GetComponent<Sumon_coins>().Get_spawn_inter() - 0.7f);
            gameObject.GetComponent<Sumon_coins>().Set_coin_bust(gameObject.GetComponent<Sumon_coins>().Get_coin_bust() + 2);

        }
        if (level_of_tower == 2)
        {
            

            gameObject.GetComponent<Sumon_coins>().Set_coin_bust(gameObject.GetComponent<Sumon_coins>().Get_coin_bust() + 2);
        }
        if (level_of_tower == 3)
        {
            gameObject.transform.localScale += new Vector3(0.05f, 0.05f, 0.05f);

            gameObject.GetComponent<Sumon_coins>().Set_spawn_inter(gameObject.GetComponent<Sumon_coins>().Get_spawn_inter() - 0.7f);
            gameObject.GetComponent<Sumon_coins>().Set_coin_bust(gameObject.GetComponent<Sumon_coins>().Get_coin_bust() + 2);
        }

    }
    void Update()
    {
        if (Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.Sta = "колво монет за башню: " + gameObject.GetComponent<Sumon_coins>().Get_coin_bust() + " интер/дохода: " + Convert.ToString(gameObject.GetComponent<Sumon_coins>().Get_spawn_inter());

            Tower_level_up.Desc = "ѕосто€лый двор" + "\n" + "ѕриносит <color=green>пассивный доход</color>, в зависимости от <color=yellow>окружающих его сооружений</color>";
        }
        if (level_of_tower == 0 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 360;
        }
        if (level_of_tower == 1 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 470;
        }
        if (level_of_tower == 2 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 590;
        }
        if (level_of_tower == 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Tower_level_up.cost = 680;
        }
        if (level_of_tower > 3 && Tower_level_up.Get_tower() == gameObject)
        {
            Destroer_button.cost = 340;
            Tower_level_up.cost = -1;
        }
    }
}
