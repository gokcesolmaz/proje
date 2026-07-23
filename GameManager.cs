using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Oyun Durumları")]
    public bool isGameOver = false;
    public bool isGameWon = false;

    [Header("UI Panelleri")]
    public GameObject gameOverPanel;
    public GameObject gameWinPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void CheckPlayerHealthOrBar(float currentBarValue, float maxBarValue)
    {
        if (currentBarValue >= maxBarValue && !isGameOver)
        {
            GameOver();
        }
    }

    public void CheckRemainingEnemies(int enemyCount)
    {
        if (enemyCount <= 0 && !isGameWon)
        {
            GameWin();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        Debug.Log("Oyun Bitti!");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void GameWin()
    {
        isGameWon = true;
        Time.timeScale = 0f;
        Debug.Log("Kazandın!");

        if (gameWinPanel != null)
            gameWinPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}