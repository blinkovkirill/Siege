using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin_mowing_and_destroy : MonoBehaviour
{
    [SerializeField] float speed;
   
    void Start()
    {
        Invoke("Destroer", 0.7f);
    }

    private void Destroer()
    {
        Destroy(gameObject);
    }
    void Update()
    {
        transform.Translate(0,0,-speed * Time.deltaTime * 200);
        transform.Rotate(0, 0, 5f);
        
    }
}
