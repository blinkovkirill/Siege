using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_chouse_tower_activation : MonoBehaviour
{
    [SerializeField] GameObject panel;
    static GameObject Panel;
    static bool temp = false;
    void Start()
    {
        temp = false;
        Panel = panel;
    }
    public static void Activation(bool ac)
    {
        temp = ac;
        Panel.SetActive(temp);
    }

    public static bool Get_activation()
    {

        return (temp);
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Tower_position.Destroer_flag();
            Tower_position.Set_temp_flag(true);
            panel.SetActive(false);
            temp = false;
        }
    }
}
