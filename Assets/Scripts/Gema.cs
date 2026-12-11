using System;
using UnityEngine;

public class Gema : MonoBehaviour
{
    [SerializeField] private string id;
    public string message;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private AudioClip gema;
    private LevelManager lm;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switch (id)
        {
            case "DobleJump":
                if (GameManager.instance.gameData.MaxJumps > 1) { Destroy(gameObject); }
                break;
            case "Dash":
                if (GameManager.instance.gameData.Dash == true) { Destroy(gameObject); }
                break;
            case "MagicAttack":
                if (GameManager.instance.gameData.MagicAttack == true) { Destroy(gameObject); }
                break;
            case "AugMaxLife":
                if (GameManager.instance.gameData.MaxLife > 50) { Destroy(gameObject); }
                break;
            case "AugMaxMana":
                if (GameManager.instance.gameData.MaxMana > 30) { Destroy(gameObject); }
                break;
            case "Slide":
                if (GameManager.instance.gameData.Slide == true) { Destroy(gameObject); }
                break;
            default:
                
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            switch (id)
            {
                case "DobleJump":
                    GameManager.instance.gameData.MaxJumps = 2;
                    particles.Play();
                    Time.timeScale = 0;
                    break;
                case "Dash":
                    GameManager.instance.gameData.Dash = true;
                    particles.Play();
                    Time.timeScale = 0;
                    col.gameObject.GetComponent<PlayerController>().SetDashTrue();
                    break;
                case "MagicAttack":
                    GameManager.instance.gameData.MagicAttack = true;
                    particles.Play();
                    Time.timeScale = 0;
                    break;
                case "AugMaxLife":
                    GameManager.instance.gameData.MaxLife = 100;
                    particles.Play();
                    Time.timeScale = 0;
                    GameManager.instance.gameData.Life = GameManager.instance.gameData.MaxLife;
                    lm.UpdateLifeBar( true);
                    break;
                case "AugMaxMana":
                    GameManager.instance.gameData.MaxMana = 50;
                    particles.Play();
                    Time.timeScale = 0;
                    GameManager.instance.gameData.Mana = GameManager.instance.gameData.MaxMana;
                    lm = GameObject.Find("LevelManager").GetComponent<LevelManager>();
                    lm.UpdateManaBar();
                    break;
                case "Slide":
                    GameManager.instance.gameData.Slide = true;
                    particles.Play();
                    Time.timeScale = 0;
                    break;
                default:
                    
                    break;
            }
            AudioManager.instance.PlaySfx(gema);
            
        }
    }
}
