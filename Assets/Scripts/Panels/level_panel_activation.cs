using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;
using UnityEngine.EventSystems;

public class level_panel_activation : MonoBehaviour
{
    [SerializeField] GameObject range;
    private GameObject new_range;
    private EventSystem eventSystem;
    private GameObject temp;

    void Start()
    {


        eventSystem = EventSystem.current;
        new_range = Instantiate(range);
        new_range.SetActive(false);
    }


    private void Active_panel()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            LayerMask groundMask = LayerMask.GetMask("Build");
            Ray ray_1 = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit_1;


            LayerMask groundMask_1 = LayerMask.GetMask("Ground");

            if (Physics.Raycast(ray, out hit, 1000f, groundMask) && eventSystem.IsPointerOverGameObject() != true && Panel_chouse_tower_activation.Get_activation() == false)
            {
                if (Level_up_panel_controller.Get_activation() == true)
                {
                    Level_up_panel_controller.Activation(false);
                    new_range.SetActive(false); 
                }
                else
                {
                    
                    temp = hit.collider.gameObject;
                    if(temp.transform.parent.gameObject.GetComponent<Enemy_detecting>() != null)
                    {
                        new_range.SetActive(true);
                        new_range.transform.position = temp.transform.position;

                        new_range.transform.localScale = new Vector3(temp.transform.parent.gameObject.GetComponent<Enemy_detecting>().Get_radius(), temp.transform.parent.gameObject.GetComponent<Enemy_detecting>().Get_radius(), 100);

                    }

                    Tower_level_up.Set_tower(temp.transform.parent.gameObject);

                    Level_up_panel_controller.Activation(true);
                   
                }
            }

            if (Physics.Raycast(ray, out hit_1, 1000f, groundMask_1) && eventSystem.IsPointerOverGameObject() != true)
            {
                Destroer_button.Set_ground(hit_1.collider.gameObject);
            }

        }
    }
   
    void Update()
    {
        if (Level_up_panel_controller.Get_activation() == false && new_range.activeSelf == true)
        {
            new_range.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            new_range.SetActive(false);
            Level_up_panel_controller.Activation(false);
        }
        Active_panel();
    }
}
