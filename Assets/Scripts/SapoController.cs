using System.Collections;
using UnityEngine;

public class SapoController : EnemyController
{
    void Start()
    {
        base.Start();
        StartCoroutine(Sonido());
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }

    IEnumerator Sonido()
    {
        while (life > 0)
        {
            if (following)
            {
                AudioManager.instance.PlaySfx(attackingSound);
            }
            yield return new WaitForSeconds(2);
        }
    }
}
