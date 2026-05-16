using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotSmash : MonoBehaviour
{

    public GameObject smashFX;
    public GameObject coin;
    AudioManager audioManager;

    public int lowerBound = 1;
    public int upperBound = 3;
    
    void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
    }

    
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "HitCollider") {
            StartCoroutine(Smash());
        }
    }

    private IEnumerator Smash()
    {
        Instantiate(smashFX, transform.position, transform.rotation);
        audioManager.PlaySound(audioManager.potSmash);
        // Decide how many coins are dropped
        int numberOfCoins = Random.Range(lowerBound, upperBound);
        for (int i = 0; i < numberOfCoins; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.1f, 0.1f), -0.1f, 0f);
            Vector3 pos = transform.position + offset;
            Instantiate(coin, pos, Quaternion.identity);
        }
        yield return null;
        Destroy(gameObject);
    }
}
