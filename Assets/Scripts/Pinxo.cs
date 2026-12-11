using System;
using UnityEngine;

public class Pinxo : MonoBehaviour
{
    [SerializeField] private AudioClip playerImpact;
    [SerializeField] private float damage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            col.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            AudioManager.instance.PlaySfx(playerImpact);
        }
    }
}
