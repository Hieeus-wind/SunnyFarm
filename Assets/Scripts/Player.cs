using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt Di Chuyển")]
    public float walkSpeed = 4f;    
    public float runSpeed = 8f;

    [Header("Cài đặt Tấn Công")]
    public Transform hitbox;
    public float hitboxActiveTime = 0.3f;

    [Header("Cài đặt Máu")]
    public int maxHealth = 100;
    public int currentHealth;
    public Image Health_Fill;

    [Header("Túi Đồ")]
    public TextMeshProUGUI woodCountText;

    [Header("Components")]
    private Rigidbody2D rb;
    private Animator anim;

    // Trạng thái Nhân Vật
    public bool isDead = false;
    private bool isAttacking = false;
    private bool isChopping = false;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0;
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateWoodUI();

        if (GameManager.instance != null)
        {
            UpdateWoodUI();
        }
        if (hitbox != null)
        {
            hitbox.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Kiểm tra Chết
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Kiểm tra Tấn công
        if (isAttacking || isChopping)
        {
            rb.linearVelocity = Vector2.zero;
            
            // Khóa cứng vị trí để không bị đẩy trượt
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            anim.SetBool("isWalking", false);
            anim.SetBool("isRunning", false);
            return;
        }
        else
        {
            // Mở khóa khi hết đánh
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // Input Tấn công
        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartAttack();
            return;
        }

        // Input chặt cây
        if (Input.GetKeyDown(KeyCode.C))
        {
            StartChop();
            return;
        }
        // Xử lý Di chuyển
        MoveLogic();
    }

    // Hàm xử lý di chuyển
    void MoveLogic()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 moveDirection = new Vector2(moveX, moveY);
        if (moveDirection.magnitude > 1) moveDirection = moveDirection.normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        rb.linearVelocity = moveDirection * currentSpeed;

        // Chỉ cho phép quay mặt khi KHÔNG đánh và KHÔNG chặt
        if (!isAttacking && !isChopping)
        {
            if (moveX > 0 && !isFacingRight) Flip();
            else if (moveX < 0 && isFacingRight) Flip();
        }

        bool isMoving = moveDirection.magnitude > 0;
        anim.SetBool("isWalking", isMoving);
        anim.SetBool("isRunning", isMoving && isRunning);

    }

// --- HỆ THỐNG CHẶT CÂY ---

    void StartChop()
    {
        isChopping = true;
        anim.SetTrigger("Chop");
        
        // Tự tắt sau 0.5s phòng khi animation lỗi
        CancelInvoke(nameof(EndChop));
        Invoke(nameof(EndChop), 0.5f); 
    }

    public void EnableChopHitbox()
    {
        if (hitbox != null)
        {
            HitboxTrigger trigger = hitbox.GetComponent<HitboxTrigger>();
            if (trigger != null) trigger.weaponType = 1; // Đặt loại vũ khí là Rìu
            
            hitbox.gameObject.SetActive(true);

            //Tự tắt sau 0.15s
            CancelInvoke(nameof(DisableHitbox));
            Invoke(nameof(DisableHitbox), hitboxActiveTime);
        }
    }
    public void EndChop()
    {
        isChopping = false;
        DisableHitbox(); // Tắt luôn hitbox cho chắc
    }

// --- HỆ THỐNG MÁU & CHẾT ---

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        anim.SetTrigger("Hurt");
        
        // Reset trạng thái ngay lập tức
        isAttacking = false;
        isChopping = false;
        DisableHitbox();

        if (currentHealth <= 0)
        {
            Die();
        }

        UpdateHealthUI();
    }
    
// --- NHÂN VẬT CHẾT ---
    public void Die()
    {
        if (isDead) return;

        isDead = true;
        anim.SetTrigger("Die");

        DisableHitbox();

        if (Health_Fill != null)
        {
            Health_Fill.transform.parent.gameObject.SetActive(false);
        }

        Collider2D myCollider = GetComponent<Collider2D>();
        if (myCollider != null)
        {
            myCollider.enabled = false;
        }
    }

// --- HỆ THỐNG TẤN CÔNG ---

    // --- BẮT ĐẦU TẤN CÔNG ---
    void StartAttack()
    {
        isAttacking = true;
        anim.SetTrigger("Attack");

        // [MỚI] Bảo hiểm
        CancelInvoke(nameof(EndAttack));
        Invoke(nameof(EndAttack), 0.5f); 
    }

    // --- KÍCH HOẠT HITBOX TẤN CÔNG ---
    public void EnableAttackHitbox()
    {
        if (hitbox != null)
        {
            HitboxTrigger trigger = hitbox.GetComponent<HitboxTrigger>();
            if (trigger != null) trigger.weaponType = 0; // Đặt loại vũ khí là Kiếm
            
            hitbox.gameObject.SetActive(true);

            //Tự tắt sau 0.15s
            CancelInvoke(nameof(DisableHitbox));
            Invoke(nameof(DisableHitbox), hitboxActiveTime);
        }
    }

    // --- KẾT THÚC TẤN CÔNG ---
    public void EndAttack()
    {
        isAttacking = false;
        DisableHitbox(); // Tắt hitbox
    }

    // --- TẮT HITBOX ---
    void DisableHitbox()
    {
        if (hitbox != null) hitbox.gameObject.SetActive(false);
    }

// --- Quay mặt ---
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void UpdateHealthUI()
    {
        if (Health_Fill != null)
        {
            Health_Fill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    // --- Items ---
    public void AddItem(int amount)
    {
        GameManager.instance.woodCount += amount;
        
        UpdateWoodUI();
    }

    // Cập nhật UI gỗ
    void UpdateWoodUI()
    {
        if (woodCountText != null)
        {
            woodCountText.text = GameManager.instance.woodCount.ToString();
        }
    }
}