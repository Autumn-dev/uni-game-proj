using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RUMBLING : MonoBehaviour
{
    AudioManager audioManager;
    void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
        audioManager.startRumbling();
        Debug.Log("YOU HAVE MADE A TERRIBLE MISTAKE");
    }

    
    void Update()
    {

    }
}
