using UnityEngine;

public class ControllAnimatorPlayer : MonoBehaviour
{
    private PlayerController player;
    [SerializeField] private AudioClip landImpact;

    void Start()
    {
        player = transform.parent.GetComponent<PlayerController>();
    }

    public void FinishAttack1()
    {
        player.FinishAttack1();
    }

    public void FinishAttack2()
    {
        player.FinishAttack2();
    }

    public void FinishHardAttack()
    {
        player.FinishHardAttack();
    }

    public void Land()
    {
        AudioManager.instance.PlaySfx(landImpact);
    }
}
