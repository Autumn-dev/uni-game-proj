using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCinteraction : MonoBehaviour
{

    private bool playerInRange;

    GameManager gameManager;
    
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerInRange) {
            if (gameManager.shopStatus())
            {
                gameManager.closeShop();
            } else {
                gameManager.openShop();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) {
            playerInRange = false;
            if (gameManager.shopStatus())
            {
                gameManager.closeShop();
            }
        }
    }
}
