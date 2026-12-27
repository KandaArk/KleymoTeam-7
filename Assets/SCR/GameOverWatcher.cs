using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverWatcher : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Имя сцены главного меню (должна быть добавлена в Build Settings)")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Tooltip("Опционально: UI панель с надписью 'Вы проиграли'")]
    [SerializeField] private GameObject gameOverUIPanel;

    private void Start()
    {
        PlayerStats.OnStatsChanged += CheckGameOver;
        CheckGameOver(); 
    }

    private void OnDestroy()
    {
        PlayerStats.OnStatsChanged -= CheckGameOver;
    }

    private void CheckGameOver()
    {
        bool isDead = PlayerStats.Health <= 0;
        bool isStarving = PlayerStats.Hungry >= 100;
        bool isExhausted = PlayerStats.Fatigue >= 100;

        if (isDead || isStarving || isExhausted)
        {
            TriggerGameOver(isDead, isStarving, isExhausted);
        }
    }

    private void TriggerGameOver(bool dead, bool starved, bool exhausted)
    {
        Debug.LogWarning("=== GAME OVER ===");
        if (dead) Debug.Log("Причина: Здоровье упало до 0");
        if (starved) Debug.Log("Причина: Критический голод (100)");
        if (exhausted) Debug.Log("Причина: Критическая усталость (100)");

        PlayerStats.OnStatsChanged -= CheckGameOver;

        if (gameOverUIPanel != null)
            gameOverUIPanel.SetActive(true);

        Invoke(nameof(LoadMainMenu), 2.5f);
    }

    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}