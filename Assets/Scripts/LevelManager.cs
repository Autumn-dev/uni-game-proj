using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int enemiesKilled;

    public GameObject enemy;
    public GameObject demon;
    public GameObject nextLevelText;
    public GameObject spawnManager;
    public GameObject demonSpawnManager;
    private Transform[] spawnPoints;
    private GameObject[] demonLevel;
    private GameObject[] levelArray;
    public GameObject shopLevel;
    private Vector3 spawnPos;
    private int count;
    private int spawnIndex;
    public int roomState; //0 for not clear, 1 for clear


    private GameObject currentLevel;

    private GameObject player;

    public int enemiesSpawnedConst;
    public int enemiesTotal = 0;//aim to increase by 1.25 each level (30, 38, 48, 60, 75, 94) can change this by difficulty
    public int levelNumber = 0; //aim to have 6 rooms, room 7 being shop
    public int shopChance; //this will range from 15% to 80%, dont float it for simplicity. When a shop is spawned we'll go to 0

    // Start is called before the first frame update
    
    void destroyEntities() {
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag("Coin");

        // Loop through each object and destroy it
        foreach (GameObject obj in objectsWithTag)
        {
            Destroy(obj);
        }
    }

    void onRoomEnter()
    {
        destroyEntities();
        switch(levelNumber)
        {
            case 1:
                enemiesTotal = 3;
                break;
            case 2:
                enemiesTotal = 7;
                break;
            case 3:
                enemiesTotal = 12;
                break;
            case 4:
                enemiesTotal = 12;
                break;
            case 5:
                enemiesTotal = 14;
                break;
            case 6:
                enemiesTotal = 16;
                break;
            default:
                enemiesTotal = 18; //from room 7 onwards we'll spawn 18 mobs
                break;
        }

        
    }

    void init()
    {
        onRoomEnter();
        count = spawnManager.transform.childCount;
        spawnPoints = new Transform[count];
        if(currentLevel != demonLevel[0]){
            for(int i = 0; i < count; i++)
            {
                spawnPoints[i] = spawnManager.transform.GetChild(i);
            }
        }else{
            for(int i = 0; i < count; i++)
            {
                spawnPoints[i] = demonSpawnManager.transform.GetChild(i);
            }
        }
        if(currentLevel != shopLevel){
        InvokeRepeating("spawnEnemy", 3, 2);
        }
    }
    
    void spawnEnemy()
    {
        
        spawnIndex = Random.Range(0, count);
        
        if(currentLevel == demonLevel[0]){
            Instantiate(demon, spawnPoints[spawnIndex].position, enemy.transform.rotation);
        }else{
         Instantiate(enemy, spawnPoints[spawnIndex].position, enemy.transform.rotation);
        }

        enemiesSpawnedConst++;
        if(enemiesSpawnedConst >= enemiesTotal || player.GetComponent<PlayerController>().checkIfDead())
        {
            CancelInvoke();
        }
        
    }

    public int getRoomState()
    {
        return roomState;
    }
    
    public void setRoomState(int state)
    {
        roomState = state;
    }

    public void enemyIsKill()
    {
        
        enemiesKilled++;
        if(enemiesKilled >= enemiesTotal)
        {
            roomState = 1;
            Instantiate(nextLevelText, player.transform.position, Quaternion.Euler(0, 0, 0));
        }
    }
    
    public int getLevels()
    {
        return levelNumber;
    }

    void Start()
    {
        roomState = 1;
        shopChance = 0;
        demonLevel = GameObject.FindGameObjectsWithTag("demonLevel");
        levelArray = GameObject.FindGameObjectsWithTag("Level");
        for(int i = 0; i < levelArray.Length; i++)
        {
            levelArray[i].SetActive(false);
        }
        shopLevel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
        currentLevel = GameObject.Find("Level0_tilemap");
        currentLevel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
        if(currentLevel == shopLevel)
        {
            roomState = 1;
        }
    }
    public void doorInteract()
    {
        if(currentLevel == shopLevel|| levelNumber == 0 || enemiesKilled == enemiesTotal && roomState == 1){
            int randomLevel = Random.Range(0, levelArray.Length);
            currentLevel.SetActive(false);
            if(levelNumber > 4 && Random.Range(1,100) < 33)
            {
                currentLevel = demonLevel[0];
            }else{
              currentLevel = levelArray[randomLevel];
            }
            if(Random.Range(1,100) < shopChance)
            {
                currentLevel = shopLevel;
                shopChance = -1;
                roomState = 1;
            }
            currentLevel.SetActive(true);
            levelNumber++;
            if(shopChance != -1)
            {
                shopChance += 15;
            }
        enemiesSpawnedConst = 0;
        enemiesKilled = 0;
        init();
        }
    }
}
