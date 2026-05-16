using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public GameObject deathScreen;
    public GameObject shopScreen;
    public GameObject levelManager;
    
    private bool shopIsOpen;

    AudioManager audioManager;
    
    void Start()
    {
        shopIsOpen = false;
        // Get audio manager gameobject so we can change tracks depending on which scene is loaded or when a game event occurs
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
    }

    void Update()
    {

    }

    public void startGame()
    {
        audioManager.playGameMusic();
        SceneManager.LoadScene("Game");
    }

    public void gameOver()
    {
        deathScreen.SetActive(true);
    
        audioManager.playDeathMusic();
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void mainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void openShop()
    {
        shopIsOpen = true;
        shopScreen.SetActive(true);
    }

    public void closeShop()
    {
        shopIsOpen = false;
        shopScreen.SetActive(false);
    }

    public bool shopStatus()
    {
        return shopIsOpen;
    }

    public void quit()
    {
        Debug.Log("Quitting...");
        Application.Quit(); // for build only (will not work in editor)
    }

    public void rumbling()
    {
        SceneManager.LoadScene("Rumbling");
    }
}
