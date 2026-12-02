using System;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected float distanceToAttack;
    [SerializeField] protected float damage;
    [SerializeField] protected float life;
    protected float initialLife;
    [SerializeField] protected SpriteRenderer lifeBar;
    [SerializeField] protected SpriteRenderer lifeBarBackground;
    [SerializeField] protected float attackRate;
    [Header("Audio")]
    [SerializeField] protected AudioClip hitSound;
    [SerializeField] protected AudioClip deathSound, growlSound, playerHitSound, attackingSound;

    protected bool isDead;
    protected bool following;
    protected float timePass;
    protected bool attacking;
    protected Vector3 direction;
    
    protected Transform player;
    protected Rigidbody2D rb;
    protected Animator animator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        initialLife = life;
        rb = GetComponent<Rigidbody2D>();
        animator = transform.GetChild(0).GetComponent<Animator>();
    }

    // Update is called once per frame
    protected void Update()
    {
        //mort
        if (isDead)
        {
            return;
        }
        timePass += Time.deltaTime;
        //Moviment
        if (following)
        {
            animator.SetBool("Run", true);
            direction = player.position - transform.position;
            if (direction.x < 0) //cap a l'esquerra
            {
                rb.linearVelocityX = -speed;
                transform.eulerAngles = Vector3.zero;
            }
            else //dreta
            {
                rb.linearVelocityX = speed;
                transform.eulerAngles = new Vector3(0, 180, 0);
            }

            if (Mathf.Abs(direction.x) <= distanceToAttack)
            {
                //ataca
                rb.linearVelocityX = 0;
                animator.SetBool("Run", false);
                //Attack();
                attacking = true;
                AudioManager.instance.PlaySfx(attackingSound);
            }
            else
            {
                attacking = false;
            }
        }

        if (attacking)
        {
            if (timePass >= attackRate)
            {
                Attack();
                timePass = 0;
            }
        }
    }

    //Attack
    protected virtual void Attack()
    {
        animator.SetTrigger("Attack");
    }

    //damage i mort
    public virtual void TakeDamage(float _damage)
    {
        life -= _damage;
        lifeBar.size = new Vector2(life/initialLife, lifeBar.size.y);
        if (life <= 0 && isDead == false)
        {
            animator.SetTrigger("Death");
            rb.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<Collider2D>().enabled = false;
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            lifeBar.size = new Vector2(0, lifeBar.size.y);
            lifeBarBackground.size = new Vector2(0, lifeBarBackground.size.y);
            AudioManager.instance.PlaySfx(deathSound);
            AudioManager.instance.PlaySfx(growlSound);
        }
        else
        {
            animator.SetTrigger("Hit");
            AudioManager.instance.PlaySfx(hitSound);
        }
    }

    public void SetPlayer(Transform _player)
    {
        player = _player;
        following = true;
    }

    public void StopFollowing()
    {
        following = false;
    }

    protected void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            col.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            AudioManager.instance.PlaySfx(playerHitSound);
        }
    }
}
