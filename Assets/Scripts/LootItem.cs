using UnityEngine;

public class LootItem : MonoBehaviour
{
    [Header("Cài Đặt")]
    public int amount = 1;
    public float jumpForce = 3f;
    public float delayPickup = 0.5f;

    private Rigidbody2D rb;
    private bool canPickup = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 ramDomDir = Random.insideUnitCircle.normalized;
        rb.AddForce(ramDomDir * jumpForce, ForceMode2D.Impulse);
        Invoke(nameof(EnablePickup), delayPickup);
    }

    void EnablePickup()
    {
        canPickup = true;
    }

    // Xử lý va chạm với Player để nhặt đồ
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canPickup) return;

        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.AddItem(amount);
                Destroy(gameObject);
            }
            Destroy(gameObject);
        }
    }
}
