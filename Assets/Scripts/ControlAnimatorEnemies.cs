using UnityEngine;

public class ControlAnimatorEnemies : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] AudioClip fireThrowDemonio;
    public void GoblinLanzaAttack()
    {
        transform.parent.GetComponent<GoblinController>().LanzarLanza();
    }

    public void DemonioFireAttack()
    {
        transform.GetChild(0).gameObject.SetActive(true);
        AudioManager.instance.PlaySfx(fireThrowDemonio);
    }

    public void DemonioFireStop()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }

    public void BossSpikesAttack()
    {
        transform.parent.GetComponent<BossController>().ThrowSpikes();
    }
}
