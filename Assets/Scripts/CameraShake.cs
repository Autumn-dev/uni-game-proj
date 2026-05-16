using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{

    public float shakeDuration = 0.3f;
    public float shakeIntensity = 0.1f;
    private Vector3 originalPosition;

    void Start()
    {

    }

    void Update()
    {
        
    }

    public void doShake()
    {
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        originalPosition = transform.position;
        float elapsedTime = 0f;
        while (elapsedTime < shakeDuration)
        {
            Vector2 shakeOffset2D = Random.insideUnitCircle * shakeIntensity;
            transform.position = originalPosition + new Vector3(shakeOffset2D.x, shakeOffset2D.y, -1.0f);
            elapsedTime += Time.deltaTime;

            yield return null;
        }
    }
}
