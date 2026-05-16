using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    Animator anim;
    Inventory inventory;
    AudioManager audioManager;

    private Vector2 movement;
    private Vector2 playerInput;
    private Vector2 dashDirection;
    private Vector3 mousePosition;
    private Vector3 centerScreen;
    private Vector3 vectorToMouse;

    // Dashing
    private bool dash;
    private bool isDashing;
    private bool canDash = true;
    private float dashTimer = 0.0f;
    public float dashVelocity = 10.0f;
    public float dashTime = 0.13f;
    public float cooldown = 1.0f;

    // Attack
    private bool atk;
    public float atkSpeed = 0.5f;
    private bool isAttacking;
    private float mouseAngle;
    private int hitDamage = 1;

    // Movement input
    private float h;
    private float v;
    public float moveSpeed;

    // *spotted a bug where the player could briefly attack while dead, so added this bool to prevent this*
    // *this was likely due to the delay implemented with the death animation*
    private bool isDead;
    // Must be floats and not ints so the HPbar works properly
    private float HP;
    public float maxHP = 10;
    private bool healPressed;

    private bool isHealing;

    // Dash and slash attack colliders, and blood
    public GameObject dashFX;
    public GameObject slashFX;
    public GameObject hitFX;

    public GameManager gameManager;

    public GameObject levelManager;

    // GUI elements
    public Image HPbar;
    public Image dashCooldownIndicator;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        dashTimer = cooldown;
        isDead = false;
        inventory = GetComponent<Inventory>();
        HP = maxHP;
        isHealing = false;
        isAttacking = false;
        isDashing = false;
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
        audioManager.playGameMusic();
    }

    void Update()
    {
        // get keyboard inputs + conditions for movement
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");
        // Attack is left-click, dash is SPACEBAR, Heal is 'E'
        atk = Input.GetMouseButtonDown(0) && !gameManager.shopStatus(); // Player cannot attack while shop GUI is open
        // Cannot dash while attacking
        dash = Input.GetKeyDown(KeyCode.Space) && !atk;
        // Cannot heal while doing either/or
        healPressed = Input.GetKeyDown(KeyCode.F) && !atk && !dash;

        // Turn movement related inputs into Vector2
        playerInput = new Vector2(h, v).normalized;

        // mouse to player vector
        mousePosition = Input.mousePosition;
        centerScreen = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        vectorToMouse = mousePosition - centerScreen;
        mouseAngle = Mathf.Atan2(vectorToMouse.y, vectorToMouse.x);
        mouseAngle = mouseAngle  * Mathf.Rad2Deg;

        // Animations and movement
        handleDashing();
        handleAtk();
        handleHealing();
        handleRunning();

        // Update HP bar
        HPbar.fillAmount = HP / maxHP;
    }

    void FixedUpdate()
    // *had some bugs so put the code in here (as of the first day of development)*
    {
        // Move player by vector determined by inputs
        transform.position += (Vector3)(movement * Time.fixedDeltaTime);

        if (h != 0 && !isAttacking)
        {
            // If moving and not attacking, face direction of movement
            if (h == 1)
            {
                GetComponent<Transform>().rotation = Quaternion.Euler(0, 0, 0);
            }
            else
            {
                GetComponent<Transform>().rotation = Quaternion.Euler(0, 180, 0);
            }
        }
        if (isAttacking && !isDead)
        // If attacking, face towards cursor
        {
            if (mouseAngle >= -90 && mouseAngle <= 90)
            {
                GetComponent<Transform>().rotation = Quaternion.Euler(0, 0, 0);
            } else {
                GetComponent<Transform>().rotation = Quaternion.Euler(0, 180, 0);
            }
        }
    }

    void handleRunning()
    {
        // idle/running logic
        bool running = (h != 0f || v != 0f);
        anim.SetBool("isRunning", running);
    }

    void handleHealing()
    {
        // Player must not be performing any special actions or already healing
        if (!isHealing && healPressed && !isAttacking && !isDashing && HP < maxHP)
        {
             StartCoroutine(Heal());
        }
    }

    void handleDashing()
    {
        // if timer hits 0, dash is off cooldown, handle dash-cd GUI 
        if (dashTimer <= 0f)
        {
            dashTimer = 0f;
            dashCooldownIndicator.fillAmount = 0;
        }
        else
        {
            dashTimer -= Time.deltaTime;
            dashCooldownIndicator.fillAmount = cooldown - dashTimer;
        }

        // Dashing conditions, isn't already dashing, dash is off cooldown, not attacking, and dash input is true
        if (dash && canDash && dashTimer <= 0f && !isAttacking)
        {
            isDashing = true;
            canDash = false;
            dashTimer = cooldown;
            // dash direction
            dashDirection = new Vector2(h, v);
            // if not moving, use current rotation
            if (dashDirection == Vector2.zero)
            {
                // if dash direction isn't determined, dash in direction already facing
                if (GetComponent<Transform>().rotation.y == 0)
                {
                    dashDirection = new Vector2(1, 0);
                }
                else
                {
                    dashDirection = new Vector2(-1, 0);
                }
            }
            StartCoroutine(StopDash());
        }

        anim.SetBool("isDashing", isDashing);
        // Dash displacement transformation if dashing
        if (isDashing)
        {
            transform.position += (Vector3)(dashDirection.normalized * dashVelocity * Time.deltaTime);
            return;
        }
        canDash = true;
    }

    void handleAtk()
    {
        // Conditions to attack
        if (atk && !isAttacking && !isDead)
        {
            StartCoroutine(StartAttack());
        }

        if (!isAttacking)
        {
            // Allow player to move normally when not attacking
            movement = playerInput * moveSpeed;
        }
        else
        {
            // Slow and restrict movement when attacking
            movement = new Vector2(h * 0.4f, 0f);
        }
    }

    private IEnumerator StopDash()
    {
        // Angle calculation determined by inputs
        float movementAngle = Mathf.Atan2(v, h) * Mathf.Rad2Deg;
        // Create dash attack hitbox and effect and sound
        Instantiate(dashFX, transform.position, Quaternion.Euler(0f, 0f, movementAngle));
        audioManager.PlaySound(audioManager.dash);
        yield return new WaitForSeconds(dashTime);
        isDashing = false;
    }

    IEnumerator StartAttack()
    {
        isAttacking = true;
        // Create attack hitbox and effect
        Instantiate(slashFX, transform.position, Quaternion.Euler(0f, 0f, mouseAngle));
        // Animate and play sound
        anim.SetTrigger("atkTrigger");
        audioManager.PlaySound(audioManager.slash);
        // Customizable attack speed
        yield return new WaitForSeconds(atkSpeed);
        isAttacking = false;
    }

    IEnumerator Hit()
    {
        // the dash is a dodge-roll AND an attack. If the player is dashing, they cannot take damage
        if (!isDashing) {
            HP--;
        }
        if (HP <= 0) {
            StartCoroutine(Death());
        }
        // Shake camera and play sound
        audioManager.PlaySound(audioManager.playerHit);
        Camera.main.GetComponent<CameraShake>().doShake();
        // Invulnerability period
        yield return new WaitForSeconds(0.75f); 
    }

    IEnumerator Death()
    {
        moveSpeed = 0;
        isDead = true;
        anim.SetTrigger("deathTrigger");
        audioManager.PlaySound(audioManager.death);
        yield return new WaitForSeconds(1.0f);
        // Enable game over screen
        gameManager.GetComponent<GameManager>().gameOver();
        gameObject.SetActive(false);
    }

    public int getDamage() {
        // the hitDamage will vary, so we can get this value
        return hitDamage;
    }

    public bool checkIfDead() {
        // stops enemies from attacking a corpse...
        return isDead;
    }

    private IEnumerator Heal()
    {
        isHealing = true;
        if (inventory.canHeal()) {
            // freezes player for duration of animation
            float initialSpeed = moveSpeed;
            moveSpeed = 0;
            // Animate and play sound
            anim.SetTrigger("healTrigger");
            audioManager.PlaySound(audioManager.heal);
            
            // varying potion strength, get strength from inventory module
            HP += inventory.getPotionStrength();
            // handle HP overflow
            if (HP > maxHP) {
                HP = maxHP;
            } 
            
            yield return new WaitForSeconds(0.389f);
            moveSpeed = initialSpeed;
        }
        isHealing = false;
    }

    // Collision handling
    void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "HitColliderEnemy") {
            Instantiate(hitFX, transform.position, transform.rotation);
            StartCoroutine(Hit());
        }
        if (other.tag == "Coin") {
            inventory.addCoin();
        }
        if (other.tag == "Door") {
            levelManager.GetComponent<LevelManager>().doorInteract();
            if(levelManager.GetComponent<LevelManager>().getRoomState() == 1){
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(0.0f, -2.5f, 2.0f), 10);
                levelManager.GetComponent<LevelManager>().setRoomState(0);
            }
        }
        if (other.tag == "Hazard")
        {
            Instantiate(hitFX, transform.position, transform.rotation);
            StartCoroutine(Hit());
        }
    }

    public void setHitDamage(int dmgBonus) 
    {
        hitDamage += dmgBonus;
    }

    public void setMaxHP(float HPBonus)
    {
        maxHP += HPBonus;
    }
}
