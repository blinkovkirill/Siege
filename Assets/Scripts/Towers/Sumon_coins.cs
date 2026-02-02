using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sumon_coins : MonoBehaviour
{
    [SerializeField] GameObject coin;
    private GameObject new_coin;
    [SerializeField] private float spawn_interval;
    private float timer;
    private List<GameObject> Towers = new List<GameObject>(10);
    private int number_of_towers = 0;
    private int coin_bust = 1;
    void Start()
    {
        
    }

    public void Set_coin_bust(int bu)
    {
        coin_bust = bu;
    }

    public int Get_coin_bust()
    {
        return (coin_bust);
    }
    public void Set_spawn_inter(float inter)
    {
        spawn_interval = inter;
    }

    public float Get_spawn_inter()
    {
        return (spawn_interval);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            Towers.Add(other.gameObject);
        }
    }

    private void count_towers()
    {
        for(int i = 0;i < 10;i++)
        {
            if (Towers.Count > i)
            {
                if (Towers[i].GetComponent<Ground>().Get_temp() == true)
                {
                    number_of_towers += 1;
                }
            }
        }
    }
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawn_interval)
        {
            count_towers();
            Debug.Log(number_of_towers + " количество башен вокруг "); 
            coin_number.Set_coins(coin_number.Get_coins() + coin_bust * number_of_towers);
            new_coin = Instantiate(coin);
            new_coin.transform.position = gameObject.transform.position;
            number_of_towers = 0;
            timer = 0f;
        }
        
    }
}
