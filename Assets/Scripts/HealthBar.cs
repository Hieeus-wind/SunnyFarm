using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    private Transform targetTransform;
    private Vector3 originalScale;

    void Start()
    {
        targetTransform = transform.parent;
        originalScale = transform.localScale;
    }

    void LateUpdate()
    {
        if (targetTransform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        }   
        else
        {
            transform.localScale = originalScale;
        }
    }
    // Hàm cập nhật máu
    public void UpdateBar(float current, float max)
    {
        fillImage.fillAmount = current / max;
    }
}
