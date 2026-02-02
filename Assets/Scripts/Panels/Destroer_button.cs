using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Destroer_button : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    private static GameObject ground;
    public static int cost;
    void Start()
    {
        
    }

    public static GameObject Get_ground()
    {
        return (ground);
    }
    public static void Set_ground(GameObject gr)
    {
        ground = gr;
    }

    public void OnButtonClick()
    {
        if (Tower_level_up.cost > 0)
        {
            coin_number.Set_coins(coin_number.Get_coins() + Tower_level_up.cost / 4);
        }
        else
        {
            coin_number.Set_coins(coin_number.Get_coins() + cost);
        }
        ground.GetComponent<Ground>().Set_temp(false);
        Destroy(Tower_level_up.Get_tower());
        Level_up_panel_controller.Activation(false);
    }
    void Update()
    {
        if(Tower_level_up.cost > 0)
        {
            text.text = Convert.ToString(Tower_level_up.cost / 4);

        }
        else
        {
            text.text = Convert.ToString(cost);
        }
    }
}
