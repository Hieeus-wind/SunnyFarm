using UnityEngine;
using System.Collections;

public class TreeBehavior : MonoBehaviour
{
    [Header("Thông số Cây")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Hiệu ứng")]
    public GameObject woodChipPrefab;
    public Transform hitPoint;

    [Header("Drop Item")]
    public GameObject logPrefab;

    private Vector3 originalPos;
    private bool isShaking = false;

    void Start()
    {
        currentHealth = maxHealth;
        originalPos = transform.localPosition;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Chạy hiệu ứng Rung 
        if (!isShaking) StartCoroutine(ShakeEffect());

        // Bắn ra mùn cưa
        if (woodChipPrefab != null)
        {
            // Tạo hiệu ứng ngay tại vị trí cây
            Vector3 spawnPos = (hitPoint != null) ? hitPoint.position : transform.position;
            Instantiate(woodChipPrefab, spawnPos, Quaternion.identity);
        }

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        if (logPrefab != null)
        {
            // Tạo Item gỗ tại vị trí cây
            Instantiate(logPrefab, transform.position, Quaternion.identity);
        }
        // Cây bị phá hủy
        Destroy(gameObject);
    }

    IEnumerator ShakeEffect()
    {
        isShaking = true;
        float duration = 0.15f; // Rung lâu hơn xíu
        float magnitude = 0.08f; // Rung nhẹ nhàng

        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Rung theo trục X
            float x = Random.Range(-1f, 1f) * magnitude;
            // Trục Y rung
            float y = Random.Range(-0.2f, 0.2f) * magnitude; 

            transform.localPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
        isShaking = false;
    }
}