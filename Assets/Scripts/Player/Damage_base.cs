using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Damage_base : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI number_of_HP;
    [SerializeField] GameObject panel;
    static int HP = 10;
    void Start()
    {
        HP = 10;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    public static int Get_HP()
    {
        return (HP);
    }

    public static void Set_HP(int hp)
    {
        HP = hp;
    }

    
    void Update()
    {
        number_of_HP.text = " õ " + Convert.ToString(HP);
        if(HP<=0)
        {
            Time.timeScale = 0f;
            panel.SetActive(true);
        }
    }
}
