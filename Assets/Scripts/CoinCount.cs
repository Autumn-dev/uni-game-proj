using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoinCount : MonoBehaviour
{
    public GameObject player;
    int coins;
    public TextMeshProUGUI countText;

    void Start()
    {
        coins = player.GetComponent<Inventory>().getCoins();
    }

    
    void Update()
    {
        coins = player.GetComponent<Inventory>().getCoins();
        countText.text = "" + coins;
    }
}
