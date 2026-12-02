using UnityEngine;

public class Door : MonoBehaviour
{
    //[SerializeField] private int id;
    private Animator anim;
    [SerializeField] private Animator loQueAbra;
    private bool open;

    [Header("Audio")]
    [SerializeField] protected AudioClip palancaSound;
    [SerializeField] protected AudioClip doorSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        open = false;
        
        if (GameManager.instance.scenarioData.DoorOpen == true)
        {
            OpenDoor();
            open = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player" && !open)
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        loQueAbra.SetBool("Open", true);
        anim.SetTrigger("Open");
        GameManager.instance.scenarioData.DoorOpen = true;
        AudioManager.instance.PlaySfx(palancaSound);
        AudioManager.instance.PlaySfx(doorSound);
        open = true;
    }
}
