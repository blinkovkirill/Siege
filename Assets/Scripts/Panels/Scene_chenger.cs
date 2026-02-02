using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] string scene_name;
    void Start()
    {
        
    }

    public void OnButtonClick()
    {
        SceneManager.LoadScene(scene_name);
    }

    void Update()
    {
        
    }
}
