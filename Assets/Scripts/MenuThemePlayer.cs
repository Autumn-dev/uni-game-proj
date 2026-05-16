using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuThemePlayer : MonoBehaviour
{

    AudioManager audioManager;
    
    void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
        audioManager.playMenuMusic();
    }

    
    void Update()
    {
        
    }
}
