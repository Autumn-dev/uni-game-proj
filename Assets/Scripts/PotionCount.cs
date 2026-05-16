using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PotionCount : MonoBehaviour
{
    
    public GameObject player;
    int potions;
    public TextMeshProUGUI countText;

    void Start()
    {
        potions = player.GetComponent<Inventory>().getPotions();
    }

    
    void Update()
    {
        potions = player.GetComponent<Inventory>().getPotions();
        countText.text = "" + potions;
    }
}
