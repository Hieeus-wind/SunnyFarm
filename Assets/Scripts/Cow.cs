using UnityEngine;

public class Cow : MonoBehaviour
{
    public float moveSpeed = 1f;

    private Animator anim;
    private SpriteRenderer sr;
    private Vector2 dir;
    private float timer;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        PickRandomDirection();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            PickRandomDirection();

        // Di chuyển tự động
        transform.Translate(dir * moveSpeed * Time.deltaTime);

        // Animation
        bool walking = dir.sqrMagnitude > 0.01f;
        anim.SetBool("isWalking", walking);

        // Lật trái/phải
        if (Mathf.Abs(dir.x) > 0.1f)
            sr.flipX = dir.x > 0;
    }

    void PickRandomDirection()
    {
        // 70% đứng im, 30% đi
        if (Random.value < 0.7f)
        {
            dir = Vector2.zero;
        }
        else
        {
            dir = Random.insideUnitCircle.normalized;
        }

        // Thời gian đổi hướng ngẫu nhiên 1–3 giây
        timer = Random.Range(1f, 3f);
    }
}
