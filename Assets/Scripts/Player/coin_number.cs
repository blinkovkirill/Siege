using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class coin_number : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI number_of_coins;
    static int coins = 200;
    void Start()
    {
        coins = 200;
    }

    public static int Get_coins()
    {
        return (coins);
    }

    public static void Set_coins(int coi)
    {
        coins = coi;
    }
    void Update()
    {
        number_of_coins.text =" õ "+ Convert.ToString(coins);
    }
}
