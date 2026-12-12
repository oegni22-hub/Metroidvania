using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private AudioClip theme;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.instance.PlayMusic(theme);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ContinuarButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("ForestStart");
    }
}
