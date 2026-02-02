using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate_tower : MonoBehaviour
{
    void Update()
    {
        if (gameObject.GetComponent<Enemy_detecting>().Get_enemys() != null)
        {
            gameObject.transform.LookAt(gameObject.GetComponent<Enemy_detecting>().Get_enemys().transform);

        }
    }
}
