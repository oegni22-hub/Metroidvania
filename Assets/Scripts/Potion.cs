using System;
using UnityEngine;

public class Potion : MonoBehaviour
{
    private LevelManager lm;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lm = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            GameManager.instance.gameData.PotionsCount++;
            lm.UpdatePocionesText();
            Destroy(gameObject);
        }
    }
}
