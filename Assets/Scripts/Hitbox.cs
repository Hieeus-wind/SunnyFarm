using UnityEngine;
using System.Collections.Generic;
public class HitboxTrigger : MonoBehaviour
{
    [Header("Chỉ số sát thương")]
    public int damage = 20;
    public int treeDamage = 1;

    [Header("Lực đẩy lùi")]
    public float knockbackForce = 5f;

    [Header("Cài đặt")]
    public LayerMask targetLayers; 

    [HideInInspector] 
    public int weaponType = 0; 

    private List<GameObject> hitObjects = new List<GameObject>();

    private void OnEnable()
    {
        hitObjects.Clear();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Kiểm tra Layer
        if ((targetLayers & (1 << other.gameObject.layer)) == 0)
            return;

        // Tránh trừ máu nhiều lần trong cùng 1 lần kích hoạt hitbox
        if (hitObjects.Contains(other.gameObject))
            return;
        
        bool hasHit = false; // Biến kiểm tra đã trúng mục tiêu nào chưa
        
        // CHECK: Có phải chém trúng Enemy
        if (other.CompareTag("Enemy"))
        {
            // Lấy script EnemyAI ra để trừ máu
            EnemyAI enemy = other.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                enemy.GetKnockback(transform.parent.position, knockbackForce);
                hasHit = true;
            }
        }
        // CHECK: Có phải chém trúng Tree
        else if (other.CompareTag("Tree"))
        {
            // Chỉ Rìu (Type 1) mới chặt được cây
            if (weaponType == 1)
            {
                // Lấy script TreeBehavior ra để trừ máu
                TreeBehavior tree = other.GetComponent<TreeBehavior>();
                if (tree != null)
                {
                    tree.TakeDamage(treeDamage);
                    hasHit = true;
                }
            }
        }

        // Nếu đã trúng mục tiêu, thêm vào danh sách đã trúng
        if (hasHit)
        {
            hitObjects.Add(other.gameObject);
        }
    }
}