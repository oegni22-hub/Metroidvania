using System;
using System.Collections;
using UnityEngine;

public class DemonioController : EnemyController
{
    [Header("Audio")]
    [SerializeField] private AudioClip explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        if (isDead)
        {
            StartCoroutine(ExplosionSound());
            Destroy(gameObject, 1.5f);
        }
    }

    IEnumerator ExplosionSound()
    {
        yield return new WaitForSeconds(0.5f);
        AudioManager.instance.PlaySfx(explosion);
    }
}
