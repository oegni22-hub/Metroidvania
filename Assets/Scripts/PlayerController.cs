using System.Collections;
using Mono.Cecil;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    
    [Header("Inmunity")]
    [SerializeField] private float inmunityTime;
    [SerializeField] private AnimationCurve inmunityAnim;
    
    [Header("Dash")]
    [SerializeField] private float dashSpeed;
    private bool dash;
    [SerializeField] private float dashCoolDawn;
    [SerializeField] private SpriteRenderer staminaBar;
    [SerializeField] private SpriteRenderer staminaBackground;
        
    [Header("Progectile")]
    [SerializeField] private GameObject fire;
    [SerializeField] private float fireVelocity;
    [SerializeField] private float fireExpence;

    [Header("Audio")]
    [SerializeField] private AudioClip magic;
    [SerializeField] private AudioClip potion, deathSound, dashSound, jumpSound, swordSound, swordHardAttack, stepsSound;
    
    private int jumpCount;
    private int comboCount;
    private bool canMove = true;
    private bool moving = false;
    private bool isGrounded;
    private bool slide;

    private Rigidbody2D rb;
    private Animator animator;

    private LevelManager lm;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        staminaBar.enabled = false;
        staminaBackground.enabled = false;
        rb = GetComponent<Rigidbody2D>();
        animator =transform.GetChild(0).GetComponent<Animator>();
        lm = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        StartCoroutine(Steps());
        dash = GameManager.instance.gameData.Dash;
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove)
        {
            moving = false;
            return;
        }
        //Move
        float inputX = Input.GetAxis("Horizontal");
        if (comboCount > 0)
        {
            inputX = 0;
        }
        rb.linearVelocityX = speed * inputX;
        
        //Rotation
        if (inputX > 0)
        {
            transform.eulerAngles = Vector3.zero;
            moving = true;
        }
        else if (inputX < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
            moving = true;
        }
        
        //Dash
        if (Input.GetKeyDown(KeyCode.Q) && dash)
        {
            dash = false;
            animator.SetTrigger("Dash");
            AudioManager.instance.PlaySfx(dashSound);
            StartCoroutine(DashDuration());
        }
        
        //Slide
        if (Input.GetKeyDown(KeyCode.F) && dash && GameManager.instance.gameData.Slide)
        {
            slide = true;
            dash = false;
            animator.SetTrigger("Slide");
            AudioManager.instance.PlaySfx(dashSound);
            StartCoroutine(DashDuration());
        }
        
        //Menu pausa
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            lm.ShowPausePanel();
        }
        
        //Animation
        if (inputX != 0)
        {
            animator.SetBool("Run", true);
        }
        else
        {
            animator.SetBool("Run", false);
        }
        
        //Jump
        Collider2D [] temp = Physics2D.OverlapCircleAll(transform.position, 0.01f);
        isGrounded = false;
        for (int i = 0; i < temp.Length; i++)
        {
            if (temp[i].tag == "Ground")
            {
                isGrounded = true;
            }
        }

        if (isGrounded)
        {
            animator.SetBool("Jump", false);
            animator.SetBool("Falling", false);
            jumpCount = 0;
        }
        else
        {
            if (jumpCount == 0)
            {
                jumpCount += 1;
            }
            animator.SetBool("Falling", true);
        }
        
        if (Input.GetButtonDown("Jump") && jumpCount < GameManager.instance.gameData.MaxJumps && comboCount == 0)
        {
            rb.linearVelocity = new Vector2 (rb.linearVelocityX, jumpForce);
            animator.SetBool("Jump", true);
            jumpCount++;
            AudioManager.instance.PlaySfx(jumpSound);
        }

        //Attack
        if (Input.GetButtonDown("Attack") && isGrounded)
        {
            comboCount  = Mathf.Clamp(comboCount+1, 0, 2);
            animator.SetInteger("Combo", comboCount);
            AudioManager.instance.PlaySfx(swordSound);
        }
        
        //Hard Attack
        if (Input.GetButtonDown("HardAttack") && isGrounded)
        {
            animator.SetTrigger("HardAttack");
            canMove = false;
            rb.linearVelocityX = 0;
            AudioManager.instance.PlaySfx(swordHardAttack);
        }
        
        //Magic Attack
        if (Input.GetButtonDown("Magic") && isGrounded && GameManager.instance.gameData.Mana >= fireExpence && GameManager.instance.gameData.MagicAttack)
        {
            animator.SetTrigger("Magic");
            Instantiate(fire, new Vector3(transform.position.x, transform.position.y + 0.7f, transform.position.z), transform.rotation);
            AudioManager.instance.PlaySfx(magic);
            GameManager.instance.gameData.Mana -= fireExpence;
            lm.UpdateManaBar();
            canMove = false;
            rb.linearVelocityX = 0;
        }
        
        //Poció vida
        if (Input.GetKeyDown(KeyCode.E) && GameManager.instance.gameData.PotionsCount > 0)
        {
            GameManager.instance.gameData.PotionsCount -= 1;
            lm.UpdatePocionesText();
            AudioManager.instance.PlaySfx(potion);
            StartCoroutine(LifeRecharge());
        }
    }

    public void SetDashTrue()
    {
        dash = true;
    }

    IEnumerator Steps()
    {
        while (GameManager.instance.gameData.Life > 0)
        {
            if (moving && isGrounded)
            {
                AudioManager.instance.PlaySfx(stepsSound);
                moving = false;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator LifeRecharge()
    {
        float newLife = Mathf.Clamp(GameManager.instance.gameData.Life +25, GameManager.instance.gameData.Life, GameManager.instance.gameData.MaxLife);
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            GameManager.instance.gameData.Life = Mathf.Lerp(GameManager.instance.gameData.Life, newLife, t);
            lm.UpdateLifeBar(true);
            yield return null;
        }
    }

    IEnumerator DashDuration()
    {
        staminaBackground.enabled = true;
        staminaBar.enabled = true;
        staminaBar.size = new Vector2(0, staminaBar.size.y);
        float inputX = Input.GetAxis("Horizontal");
        float t = 0;
        while (t < 0.58f)
        {
            t += Time.deltaTime;
            rb.linearVelocityX = dashSpeed * inputX;
            yield return null;
        }

        slide = false;
        StartCoroutine(DashCountdawn());
    }

    IEnumerator DashCountdawn()
    {
        float t = 0;
        while (t < dashCoolDawn)
        {
            t += Time.deltaTime;
            staminaBar.size = new Vector2(Mathf.Lerp(0, 1, t/dashCoolDawn), staminaBar.size.y);
            yield return null;
        }
        staminaBar.enabled = false;
        staminaBackground.enabled = false;
        dash = true;
    }

    public void FinishAttack1()
    {
        if (comboCount <= 1)
        {
            comboCount = 0;
            animator.SetInteger("Combo", comboCount);
        }
    }

    public void FinishAttack2()
    {
        comboCount = 0;
        animator.SetInteger("Combo", comboCount);
        canMove = true;
    }
    
    public void FinishHardAttack()
    {
        canMove = true;
    }

    public void KnockBack(Vector2 direction, float knockBackForce)
    {
        StartCoroutine(KnockBackRoutine(direction, knockBackForce));
    }

    IEnumerator KnockBackRoutine(Vector2 direction, float knockBackForce)
    {
        canMove = false;
        rb.AddForce(direction * knockBackForce);
        yield return new WaitForSeconds(0.5f);
        canMove = true;
    }

    IEnumerator TemporalInmunity()
    {
        SpriteRenderer spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        gameObject.layer = 10;
        //yield return new WaitForSeconds(inmunityTime);
        float t = 0;
        Color tempC = spriteRenderer.color;
        while (t < inmunityTime)
        {
            t += Time.deltaTime;
            float value = inmunityAnim.Evaluate(t);
            tempC.a = value;
            spriteRenderer.color = tempC;
            yield return null;
        }
        gameObject.layer = 9;
        tempC.a = 1;
        spriteRenderer.color = tempC;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        //Damage Enemy
        if (col.tag == "Enemy")
        {
            col.gameObject.GetComponent<EnemyController>().TakeDamage(GameManager.instance.gameData.Damage);
        }

        if (col.tag == "Destruible" && slide)
        {
            Destroy(col.gameObject);
        }
    }

    public void TakeDamage(float _damage)
    {
        GameManager.instance.gameData.Life -= _damage;
        lm.UpdateLifeBar();
        if (GameManager.instance.gameData.Life <= 0 && canMove)
        {
            //DEATH
            animator.SetTrigger("Death");
            canMove = false;
            rb.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<Collider2D>().enabled = false;
            rb.linearVelocity  = Vector2.zero;
            lm.GameOver();
            AudioManager.instance.PlaySfx(deathSound);
        }
        else if (GameManager.instance.gameData.Life > 0)
        {
            //HIT
            animator.SetTrigger("Hit");
            comboCount = 0;
            canMove = true;
            animator.SetInteger("Combo", comboCount);
            StartCoroutine(TemporalInmunity());
        }
    }
    
}
