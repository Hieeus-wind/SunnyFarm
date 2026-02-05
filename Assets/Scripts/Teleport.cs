using UnityEngine;
using UnityEngine.SceneManagement; // [QUAN TRỌNG] Phải có dòng này mới chuyển cảnh được

public class TeleportPortal : MonoBehaviour
{
    [Header("Cài đặt")]
    public string sceneName; // Tên màn chơi muốn chuyển đến (VD: Level2)

    private bool isPlayerInBounds = false; // Kiểm tra xem Player có đứng trong cổng không

    void Update()
    {
        // Nếu Player đang đứng trong vùng cổng VÀ bấm nút E
        if (isPlayerInBounds && Input.GetKeyDown(KeyCode.E))
        {
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {
        Debug.Log("Đang dịch chuyển sang: " + sceneName);
        // Lưu game hoặc làm gì đó ở đây trước khi chuyển...
        SceneManager.LoadScene(sceneName);
    }

    // --- XỬ LÝ VA CHẠM TRIGGER ---

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInBounds = true;
            Debug.Log("Bấm E để qua màn!");
            // Ở đây ông có thể hiện cái text "Press E" lên đầu nhân vật cho xịn
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInBounds = false;
        }
    }
}