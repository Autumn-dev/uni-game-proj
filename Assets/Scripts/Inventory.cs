using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Currency and potions handler
public class Inventory : MonoBehaviour
{

    private int coins = 0;
    public int potions = 3;
    public int potionStrength = 1;

    public int[] price;

    PlayerController player;
    AudioManager audioManager;

    void Start()
    {
        player = GetComponent<PlayerController>();
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
    }

    void Update()
    {

    }

    public int getCoins() 
    {
        return coins;
    }

    public void zeroCoins() 
    {
        coins = 0;
    }

    public void addCoin() 
    {
        coins++;
    }

    public void subtractCoin(int price)
    {
        coins -= price;
    }

    public bool canHeal() 
    {
        if (potions > 0)
        {
            potions--;
            return true;
        }
        return false;
    }

    public int getPotionStrength()
    {
        return potionStrength;
    }

    public int getPotions()
    {
        return potions;
    }

    public void buyPotion()
    {
        if (coins >= price[0]) {
            coins -= price[0];
            audioManager.PlaySound(audioManager.buy);
            potions++;
        }
    }

    public int getPrice(int index)
    {
        return price[index];
    }

    public void buyAtkDmg() {
        if (coins >= price[1]) {
            coins -= price[1];
            player.setHitDamage(1);
            audioManager.PlaySound(audioManager.powerup);
            price[1] += 10;
            Debug.Log("ATTACKBUY");
        }
    }

    public void buyMaxHP() {
        if (coins >= price[2]) {
            coins -= price[2];
            player.setMaxHP(2);
            audioManager.PlaySound(audioManager.powerup);
            price[2] = price[2] * 2;
        }
    }
}
