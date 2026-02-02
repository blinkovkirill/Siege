using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chouse_tower : MonoBehaviour
{
    [SerializeField] GameObject Tower;
    [SerializeField] int Cost;
    private GameObject tower;

    
    void Start()
    {
        
    }

    public void Chouse_TW()
    {
        if(coin_number.Get_coins() >= Cost)
        {
            coin_number.Set_coins(coin_number.Get_coins() - Cost);
            Tower_position.Destroer_flag();
            Tower_position.Set_temp_flag(true);

            tower = Instantiate(Tower);
            tower.transform.position = Tower_position.Get_Hit().transform.position + new Vector3(0, 1.7f, 0);
            Tower_position.Get_Hit().gameObject.GetComponent<Ground>().Set_temp(true);
            Panel_chouse_tower_activation.Activation(false);
        }

    }
    
    void Update()
    {
        
    }
}
