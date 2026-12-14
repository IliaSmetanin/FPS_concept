using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject winText; // Сюда перетащим наш текст
    private bool isGameOver = false;

    void Update()
    {
        // Если игра уже закончилась, ничего не проверяем
        if (isGameOver) return;

        // Ищем всех врагов на сцене по тегу "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Если врагов 0 — игрок победил
        if (enemies.Length == 0)
        {
            Win();
        }
    }

    void Win()
    {
        isGameOver = true;
        Debug.Log("ПОБЕДА!");

        // Включаем текст на экране
        if (winText != null) winText.SetActive(true);

        // Освобождаем курсор мыши (чтобы можно было нажать на кнопки, если будут)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Останавливаем время в игре (опционально)
        Time.timeScale = 0f;
    }
}