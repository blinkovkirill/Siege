using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause_panel_controller : MonoBehaviour
{
    [SerializeField] GameObject panel;
    private bool temp = true;
    void Start()
    {
        
    }

    public void OnButtonClick()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    void Update()
    {
       if (Level_up_panel_controller.Get_activation() == false && Panel_chouse_tower_activation.Get_activation() == false)
       {
            if (temp == true)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (panel.activeSelf == false)
                    {
                        temp = false;
                        Time.timeScale = 0f;
                        panel.SetActive(true);
                    }
                    else
                    {
                        temp = true;
                        panel.SetActive(false);
                        Time.timeScale = 1f;
                    }
                }
                
            }
            else
            {
                temp = true;
            }
       }
       else
       {
            temp = false;
       }
       
    }
}
