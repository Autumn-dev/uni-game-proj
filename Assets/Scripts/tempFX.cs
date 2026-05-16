using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tempfx : MonoBehaviour
{
    public float duration = 0.291f; 
    void Start()
    {

    }

    void Update()
    {
        duration -= Time.deltaTime;
        if (duration <= 0 ) {
            Destroy(gameObject);
        }
    }
}
