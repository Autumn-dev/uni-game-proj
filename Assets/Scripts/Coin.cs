using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    AudioManager audioManager;

    void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
    }


    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other) {
        // If player touches collision box, destroy and play sound
        if (other.tag == "Player") {
            audioManager.PlaySound(audioManager.coin);
            Destroy(gameObject);
        }
    }
}
