using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PriceFetch : MonoBehaviour
{
    public GameObject player;
    private int price;
    public TextMeshProUGUI priceText;

    public int itemIndex;
    
    void Start()
    {
        price = player.GetComponent<Inventory>().getPrice(itemIndex);
    }

    
    void Update()
    {
        price = player.GetComponent<Inventory>().getPrice(itemIndex);
        priceText.text = "" + price;
    }
}
