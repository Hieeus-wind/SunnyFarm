using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Biến static để các script khác gọi được ngay lập tức (GameManager.instance)
    public static GameManager instance;

    [Header("Kho Đồ Toàn Cầu")]
    public int woodCount = 0; // Số gỗ sẽ được lưu ở đây

    void Awake()
    {
        // --- LOGIC SINGLETON (Đảm bảo chỉ có 1 ông trùm duy nhất) ---
        if (instance == null)
        {
            instance = this;
            // Câu thần chú: Giữ object này sống qua các màn chơi
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // Nếu đã có 1 ông trùm rồi mà lỡ tạo thêm ông nữa -> Hủy ông mới đi
            Destroy(gameObject);
        }
    }
}