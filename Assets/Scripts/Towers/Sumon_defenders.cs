using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sumon_defenders : MonoBehaviour
{
    [SerializeField] GameObject Defender;
    private GameObject new_Defender ;
    [SerializeField] private int max_number_of_defenders;
    public int number_of_defenders = 0;
    private GameObject ward_point;
    private float timer;
    private float spawn_interval = 5;
    public List<GameObject> Defenders = new List<GameObject>();


    void Start()
    {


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
        if(other.CompareTag("Road"))
        {
        
            ward_point = other.gameObject;
        }       
    }
    private void create_defenders()
    {

            new_Defender = (Instantiate(Defender));
            Defenders.Add(new_Defender);
            new_Defender.transform.position = gameObject.transform.position;
            new_Defender.GetComponent<Defender>().Set_vard(ward_point);
            new_Defender.GetComponent<Defender>().Set_spawn_point(gameObject);
            number_of_defenders++;



    }

    private void summon_def()
    {
        for (int i = number_of_defenders; i < max_number_of_defenders;i++ )
        {

            Invoke("create_defenders", i * 0.4f);
           
            
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawn_interval)
        {
            timer = 0f;
            summon_def();
        }
        
    }
}
