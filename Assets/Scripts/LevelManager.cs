using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Transform [] spawnPoint;
    [SerializeField] private GameObject gemsPanel, gameOverPanel, winPanel, pausePanel;
    private bool panelPausaActivo = false;

    [Header("Player Visible Data")]
    [SerializeField] private Image lifeBar;
    [SerializeField] private Image manaBar;
    [SerializeField] private TextMeshProUGUI pocionesText;
    
    [Header("Musica")] 
    [SerializeField] private AudioClip themeSong;
    [Header("Audio")]
    [SerializeField] private AudioClip magicRechargeSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLifeBar();
        UpdateManaBar();
        UpdatePocionesText();
        
        Transform player = GameObject.FindWithTag("Player").transform;

        if (GameManager.instance.isFromLoad)
        {
            player.position = GameManager.instance.gameData.SavePosition;
            GameManager.instance.isFromLoad = false;
        }
        else
        {
            player.position = spawnPoint[GameManager.instance.doorToGo].position;
            player.rotation = spawnPoint[GameManager.instance.doorToGo].rotation;
        }
        
        AudioManager.instance.PlayMusic(themeSong);
    }

    // Update is called once per frame
    void Update()
    {
        //Menu pausa
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PanelPausa();
        }
        
    }

    void PanelPausa()
    {
        if (panelPausaActivo)
        {
            Time.timeScale = 0;
            pausePanel.SetActive(false);
            panelPausaActivo = false;
        }
        else
        {
            Time.timeScale = 0;
            pausePanel.transform.GetChild(0).GetComponent<Button>().Select();
            pausePanel.SetActive(true);
            panelPausaActivo = true;
        }
    }

    public void UpdateLifeBar(bool sound = false)
    {
        lifeBar.fillAmount = GameManager.instance.gameData.Life / GameManager.instance.gameData.MaxLife;
        if (sound)
        {
            AudioManager.instance.PlaySfx(magicRechargeSound);
        }
    }

    public void UpdateManaBar(bool sound = false)
    {
        manaBar.fillAmount = GameManager.instance.gameData.Mana / GameManager.instance.gameData.MaxMana;
        if (sound)
        {
            AudioManager.instance.PlaySfx(magicRechargeSound);
        }
    }
    
    public void UpdatePocionesText()
    {
        pocionesText.text = "X" + GameManager.instance.gameData.PotionsCount.ToString();
    }

    public void ShowGemMessage(string message)
    {
        gemsPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = message;
        gemsPanel.transform.GetChild(1).GetComponent<Button>().Select();
        gemsPanel.SetActive(true);
    }

    public void ContinueButton()
    {
        Time.timeScale = 1;
        gemsPanel.SetActive(false);
    }

    public void LastGemContinueButton()
    {
        gemsPanel.SetActive(false);
        winPanel.SetActive(true);
    }
    
    public void ContinueButtonPausePanel()
    {
        Time.timeScale = 1;
        pausePanel.SetActive(false);
        panelPausaActivo = false;
    }

    public void RestartButton()
    {
        Time.timeScale = 1;
        //curar
        GameManager.instance.gameData.Life = GameManager.instance.gameData.MaxLife;
        UpdateLifeBar();
        //recargar mana
        GameManager.instance.gameData.Mana = GameManager.instance.gameData.MaxMana;
        UpdateManaBar();
        //Cambio a ultima escena guardada
        SceneManager.LoadScene(GameManager.instance.gameData.Scene);
    }

    public void MainMenuButton()
    {
        GameManager.instance.gameData.Scene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(0);
    }
    
    public void GameOver()
    {
        StartCoroutine(ActivatePanelGameOver());
    }

    IEnumerator ActivatePanelGameOver()
    {
        yield return new WaitForSeconds(1);
        gameOverPanel.SetActive(true);
        gameOverPanel.transform.GetChild(1).GetComponent<Button>().Select();
        Time.timeScale = 0;
    }
}
