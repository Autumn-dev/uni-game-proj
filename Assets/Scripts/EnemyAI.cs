using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    Animator anim;
    AudioManager audioManager;
    public GameObject levelManager;

    public AudioClip attackSound;

    private Transform target;
    public float speed;
    public float detectDistance;
    public float hitDistance;
    private float distance;


    private int levelNum;
    public int HP = 3;

    private GameObject player;
    public GameObject hitCollider;
    public GameObject coin;

    private bool dead = false;
    private bool isHit = false;

    private bool isAttacking = false;
    public float attackDelay;
    public float attackAnimTime;
    public float deathAnimTime;

    // Set enemy bounty value
    public int coinDropMin;
    public int coinDropMax;
    // Set value to certain negative number so coins drop near the bottom of the sprite, not the middle
    public float coinDropYoffset;

    void Start()
    {
        

        // Have to use this instead of public declaration otherwise it causes errors
        levelManager = GameObject.FindGameObjectWithTag("LevelManager");
        player = GameObject.FindGameObjectWithTag("Player");
        // Single out the transform component of the player for readability
        target = player.GetComponent<Transform>();
        anim = GetComponent<Animator>();
        audioManager = GameObject.FindGameObjectWithTag("AudioSource").GetComponent<AudioManager>();
        HP = 3 + (getLevelNo() - 1);
    }

    void Update()
    {
        // do nothing if player is dead (used to attack the corpse...)
        if (player.GetComponent<PlayerController>().checkIfDead()) {
            anim.SetBool("isWalking", false);
            return;
        }
        // check self death status
        if (dead) {
            speed = 0;
        } else {
            if (HP <= 0) {
                setDead();
            }
        }
        // face towards the player
        if (transform.position.x > target.position.x && !dead) {
            GetComponent<Transform>().rotation = Quaternion.Euler(0, 180, 0);
        } else {
            GetComponent<Transform>().rotation = Quaternion.Euler(0, 0, 0);
        }
        // calculate distance to player
        // *This also could have been done with a second collider as a trigger, but i figured that out too late and am sticking with this method as it works just fine*
        distance = Vector2.Distance(transform.position, target.position);
        // determine action
        if (distance < detectDistance && !dead) {
            if (distance < hitDistance && !isAttacking) {
                StartCoroutine(Attack());
            }
            if (distance > hitDistance && !isAttacking) { 
                transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
                anim.SetBool("isWalking", true);
            }
        } else {
            anim.SetBool("isWalking", false);
        }
    }

    public int getLevelNo()
    {
        return levelNum = levelManager.GetComponent<LevelManager>().getLevels();

    }

    private IEnumerator Attack()
    {
        // Cannot attack while in 'hit' animation
        if (!isHit)
        {
            isAttacking = true;
            // Animate and play sound on correct frame with attack-hitbox
            anim.SetTrigger("atkTrigger");
            // collider generated when enemy animation looks like it is swinging, this takes 4/13 frames attack delay = (13 frames/12 fps) / 4frames = 0.27s (for skeleton)
            yield return new WaitForSeconds(attackDelay); 
            Instantiate(hitCollider, transform.position, transform.rotation);
            audioManager.PlaySound(attackSound);
            yield return new WaitForSeconds(attackAnimTime - attackDelay); // animation dur - attack delay duration
            isAttacking = false;
        }
    }

    private IEnumerator Hit()
    {
        isHit = true;
        // Stun enemy when hit, save initial speed
        float initialSpeed = speed;
        speed = 0;
        if (!dead) {
            anim.SetTrigger("hitTrigger");
            audioManager.PlaySound(audioManager.enemyHit);
        }
        // Invulnerability time frame
        yield return new WaitForSeconds(0.25f);
        isHit = false;
        speed = initialSpeed;
    }

    public void getHit(int damage)
    {
        HP -= damage;
        StartCoroutine(Hit());

    }

    public void setDead() 
    {
        anim.SetTrigger("deathTrigger");
        dead = true;
        StartCoroutine(Death());
    }

    private IEnumerator Death()
    {
        // Wait for animation to finish before dropping coins and dying
        yield return new WaitForSeconds(deathAnimTime);
        // Decide how many coins are dropped
        int numberOfCoins = Random.Range(coinDropMin, coinDropMax);
        for (int i = 0; i < numberOfCoins; i++)
        {
            // Scatter coins randomly
            Vector3 offset = new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(-0.1f, 0.1f), 0f);
            Vector3 pos = transform.position + offset;
            Instantiate(coin, pos + new Vector3(0f, coinDropYoffset, 0f), Quaternion.identity);
        }
        if (levelManager != null) {
            levelManager.GetComponent<LevelManager>().enemyIsKill();
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other) {
        // If hit by player-spawned attacks
        if (other.tag == "HitCollider") {
            int damage = player.GetComponent<PlayerController>().getDamage();
            getHit(damage);
        }
    }
}
