using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Tower_position : MonoBehaviour
{
    private static GameObject temp;
    [SerializeField] GameObject flag;
    static GameObject new_flag;
    private EventSystem eventSystem;
    private static bool temp_flag = true;

    private void Start()
    {
        Panel_chouse_tower_activation.Activation(false);

        eventSystem = EventSystem.current;
    }

    public static void Set_temp_flag(bool tm)
    {
        temp_flag = tm;
    }
    public static void  Destroer_flag()
    {
        if(new_flag != null)
        {
            Destroy(new_flag.gameObject);
        }
    }

    public static GameObject Get_Hit()
    {
        return (temp);
    }


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            
            LayerMask groundMask = LayerMask.GetMask("Ground");

            if (Physics.Raycast(ray, out hit, 1000f, groundMask) && eventSystem.IsPointerOverGameObject() != true && hit.collider.gameObject.GetComponent<Ground>().Get_temp() == false && Level_up_panel_controller.Get_activation() == false)
            {
               
                temp = hit.collider.gameObject;
                if(temp_flag)
                {
                    new_flag = Instantiate(flag);
                    temp_flag = false;
                }
                if (new_flag != null)
                {
                    new_flag.transform.position = hit.collider.gameObject.transform.position + new Vector3(0, 1.8f, 0);
                }
                Panel_chouse_tower_activation.Activation(true);
            }
        }
    }
}
