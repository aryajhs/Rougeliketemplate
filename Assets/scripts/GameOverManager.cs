using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;
    public PlayerHealth playerHealth;

    void Update()
    {
        if (playerHealth != null && playerHealth.currentHealth <= 0)
        {
            ShowGameOver();
        }
    }

    public void ShowGameOver()
    {
        if (!gameOverPanel.activeSelf)
        {
            gameOverPanel.SetActive(true);
            gameOverText.text = "Game Over";
            Time.timeScale = 0;
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
