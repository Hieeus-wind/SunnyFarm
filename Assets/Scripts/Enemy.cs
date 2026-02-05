using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class EnemyAI : MonoBehaviour
{
    [Header("Chỉ số")]
    public float chaseSpeed = 3f;
    public float wanderSpeed = 1.5f;
    public int damage = 10;
    public float attackCooldown = 1f;

    [Header("Phạm vi")]
    public float detectRange = 5f;
    public float stopChaseRange = 7f;

    [Header("Cài đặt máu")]
    public int maxHealth = 50;
    public int currentHealth;
    public Image Health_Fill;

    [Header("Đi lung tung")]
    public float wanderTime = 2f;
    public float idleTime = 1f;

    [Header("Sự kiện sau khi die")]
    public GameObject objectToActivate;

    // --- CÁC BIẾN RIÊNG TƯ ---
    private Rigidbody2D rb;
    private Animator anim;
    private Transform playerTarget;
    private bool isDead = false;
    private bool isChasing = false;
    private bool isKnockback = false;
    private float lastAttackTime;
    private float moveTimer;
    private Vector2 wanderDirection;
    private PlayerController targetPlayerToHit;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;
        moveTimer = wanderTime;
        UpdateHealthUI();

        // Tìm Player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead) { rb.linearVelocity = Vector2.zero; return; }

        if (isKnockback) return;

        if (playerTarget != null)
        {
            PlayerController player = playerTarget.GetComponent<PlayerController>();
            if (player != null && player.isDead)
            {
                rb.linearVelocity = Vector2.zero;
                if (anim != null)
                {
                    anim.SetBool("isWalking", false);
                }
                return;
            }
        }

        if (anim != null)
        {
            // Update Animation đi bộ
            bool isMoving = rb.linearVelocity.magnitude > 0.1f;
            anim.SetBool("isWalking", isMoving);
        }

        // Logic AI
        if (playerTarget == null)
        {
            WanderBehavior();
            return;
        }

        float distance = Vector2.Distance(transform.position, playerTarget.position);

        if (distance < detectRange) isChasing = true;
        else if (distance > stopChaseRange) isChasing = false;

        if (isChasing) ChasePlayer();
        else WanderBehavior();
    }

    // ---ĐUỔI THEO PLAYER---
    void ChasePlayer()
    {
        Vector2 direction = (playerTarget.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;
        Flip(direction.x);
    }

    // ---ĐI TUẦN NGẪU NHIÊN---
    void WanderBehavior()
    {
        moveTimer -= Time.deltaTime;
        if (moveTimer <= 0)
        {
            wanderDirection = Random.insideUnitCircle.normalized;
            moveTimer = wanderTime + idleTime;
        }

        if (moveTimer > idleTime)
        {
            rb.linearVelocity = wanderDirection * wanderSpeed;
            Flip(wanderDirection.x);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // ---QUAY MẶT---
    void Flip(float velocityX)
    {
        if (velocityX > 0.1f && transform.localScale.x < 0)
        {
            Vector3 s = transform.localScale; s.x *= -1; transform.localScale = s;
        }
        else if (velocityX < -0.1f && transform.localScale.x > 0)
        {
            Vector3 s = transform.localScale; s.x *= -1; transform.localScale = s;
        }
    }

    // ---NHẬN DAMAGE---
    public void TakeDamage(int dmg)
    {
        if (isDead) return;
        currentHealth -= dmg;
        UpdateHealthUI();
        isChasing = true;
        if (anim != null) anim.SetTrigger("Hurt");

        if (currentHealth <= 0) Die();
    }

    // ---ENEMY DIE---
    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;

        if (Health_Fill != null)
        {
            Health_Fill.transform.parent.gameObject.SetActive(false);
        }

        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
        }

        if (anim != null) anim.SetTrigger("Die");
        Destroy(gameObject, 2f);
    }

    // ---PHÁT HIỆN VA CHẠM VỚI PLAYER---
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time > lastAttackTime + attackCooldown)
            {
                PlayerController player = collision.gameObject.GetComponent<PlayerController>();
                if (player != null && !player.isDead)
                {
                    targetPlayerToHit = player;
                    rb.linearVelocity = Vector2.zero;
                    if (anim != null) anim.SetTrigger("Attack");
                    lastAttackTime = Time.time;
                }
            }
        }
    }

    // ---ANIMATION EVENT---
    public void DealDamageEvent()
    {
        if (targetPlayerToHit != null)
        {
            float distance = Vector2.Distance(transform.position, targetPlayerToHit.transform.position);
            if (distance <= 2.0f)
            {
                targetPlayerToHit.TakeDamage(damage);
            }
        }
    }
    // ---BỊ ĐẨY LÙI---
    public void GetKnockback(Vector2 senderPos, float force)
    {
        isKnockback = true;
        Vector2 direction = (transform.position - (Vector3)senderPos).normalized;
        rb.linearVelocity = direction * force;
        StartCoroutine(StopKnockback());
    }

    // ---HÀM ĐẾM GIỜ ĐỂ BỊ DỪNG ĐẨY---
    IEnumerator StopKnockback()
    {
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector2.zero;
        isKnockback = false;
    }

    // ---CẬP NHẬT THANH MÁU---
    void UpdateHealthUI()
    {
        if (Health_Fill != null)
        {
            Health_Fill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    // ---VÒNG VÀNG ENEMY---
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}