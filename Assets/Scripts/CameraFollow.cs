using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    public Vector3 camOffset = new Vector3(0.0f, 0.0f, -1.0f);
    public float smooth = 0.1f;
    private Vector3 velocity = Vector3.zero;
    private Vector3 targetPos;

    void Start()
    {
        
    }

    void Update()
    {
        // Desired position is centred on player
        targetPos = player.transform.position + camOffset;
    }
    
    void FixedUpdate()
    {
        // Utilise SmoothDamp() to create a smooth delay for the camera
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smooth);
    }
}
