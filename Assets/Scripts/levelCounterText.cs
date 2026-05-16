using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class levelCounterText : MonoBehaviour
{
    public GameObject levelManager;
    public TextMeshProUGUI textScore;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //textScore = GameObject.FindGameObjectWithTag("text");
        textScore.text ="You have cleared " + levelManager.GetComponent<LevelManager>().getLevels() + " rooms!";
    }
}
