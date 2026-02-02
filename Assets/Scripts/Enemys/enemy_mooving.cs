using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy_mooving : MonoBehaviour
{
    [SerializeField] private float speed;

    private float speed_bust = 0;

    private float temp;

    void Start()
    {
        temp = speed + speed_bust;
        speed_bust = 0;
    }
    public void Set_speed_bust(float spee)
    {
        speed_bust = spee;
        
    }
    public float Get_speed_bust()
    {
        return (speed_bust);
    }


    public void Set_speed(float spee)
    {
        speed = spee;
    }
    public float Get_speed()
    {
        return (speed);
    }
    private void Mowing()
    {
      
      transform.Translate(0, 0, -(speed + speed_bust) * Time.deltaTime);
    } 
    void Update()
    {
        Mowing();
    }
}