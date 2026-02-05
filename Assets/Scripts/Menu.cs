using UnityEngine;
using UnityEngine.SceneManagement; 

public class Menu : MonoBehaviour
{
    [Header("Panel Setting")]
    public GameObject settingsPanel; 

    // 1. Nút PLAY
    public void PlayGame()
    {
        // Load màn 1 (Gameplay)
        SceneManager.LoadSceneAsync(1);
    }

    // 2. Nút SETTING (Mở bảng)
    public void OpenSettings()
    {
        // Bật cái bảng lên
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // 3. Nút CLOSE (Tắt bảng Setting để về Menu)
    // Hàm này gắn vào nút "X" hoặc "Back" trong bảng Setting
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // 4. Nút QUIT
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Đã thoát game!");
    }
}