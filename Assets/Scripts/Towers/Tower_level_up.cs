using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tower_level_up : MonoBehaviour
{
    static GameObject tower;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] TextMeshProUGUI level;
    [SerializeField] TextMeshProUGUI Description;
    [SerializeField] TextMeshProUGUI Stats;

    public static int cost ;
    public static string Desc;
    public static string Sta;
    void Start()
    {
        
    }

    public static void Set_tower(GameObject tw)
    {
        tower = tw;
    }

    public static GameObject Get_tower()
    {
        return (tower);
    }
    public void Level_up()
    {
        if(cost <= coin_number.Get_coins() && cost >= 0)
        {
            
            if (tower.GetComponent<Defend_tower_level>() != null)
            {
                coin_number.Set_coins(coin_number.Get_coins() - cost);
                tower.GetComponent<Defend_tower_level>().Level_controller();
                tower.GetComponent<Enemy_detecting>().Set_level(tower.GetComponent<Enemy_detecting>().Get_level() + 1);

            }
            if (tower.GetComponent<Cannon_level>() != null)
            {
                coin_number.Set_coins(coin_number.Get_coins() - cost);
                tower.GetComponent<Cannon_level>().Level_controller();
                tower.GetComponent<Enemy_detecting>().Set_level(tower.GetComponent<Enemy_detecting>().Get_level() + 1);

            }
            if (tower.GetComponent<Trebuchet_level>() != null)
            {
                coin_number.Set_coins(coin_number.Get_coins() - cost);
                tower.GetComponent<Trebuchet_level>().Level_controller();
                tower.GetComponent<Enemy_detecting>().Set_level(tower.GetComponent<Enemy_detecting>().Get_level() + 1);

            }
            if(tower.GetComponent<Inn_level>() != null)
            {
                coin_number.Set_coins(coin_number.Get_coins() - cost);
                tower.GetComponent<Inn_level>().Level_controller();
                tower.GetComponent<Inn_level>().Set_level(tower.GetComponent<Inn_level>().Get_level() + 1);
            }
            if(tower.GetComponent<Barn_level>() != null)
            {
                coin_number.Set_coins(coin_number.Get_coins() - cost);
                tower.GetComponent<Barn_level>().Level_controller();
                tower.GetComponent<Barn_level>().Set_level(tower.GetComponent<Barn_level>().Get_level() + 1);

            }
        }





    }
    void Update()
    {
        Description.text = Desc;
        Stats.text = Sta;
        if (cost >= 0 && tower.GetComponent<Enemy_detecting>() != null)
        {
            text.text = Convert.ToString(cost);
            level.text = "спнбемэ " + Convert.ToString(tower.GetComponent<Enemy_detecting>().Get_level() + 1);
        }
        else if(cost >= 0 && tower.GetComponent<Inn_level>())
        {
            Destroer_button.cost = cost;
            text.text = Convert.ToString(cost);
            level.text = "спнбемэ " + Convert.ToString(tower.GetComponent<Inn_level>().Get_level() + 1);
        }
        else if (cost >= 0 && tower.GetComponent<Barn_level>())
        {
            Destroer_button.cost = cost;
            text.text = Convert.ToString(cost);
            level.text = "спнбемэ " + Convert.ToString(tower.GetComponent<Barn_level>().Get_level() + 1);
        }
        else
        {
            if(tower.GetComponent<Enemy_detecting>() != null)
            {
                level.text = "спнбемэ " + Convert.ToString(tower.GetComponent<Enemy_detecting>().Get_level() + 1);

            }
            else
            {
                level.text = "спнбемэ " + Convert.ToString(tower.GetComponent<Inn_level>().Get_level() + 1);

            }
            text.text = "у";
        }
    }
}
