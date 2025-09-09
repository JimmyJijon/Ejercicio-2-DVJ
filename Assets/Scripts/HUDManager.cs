using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Mensajes")]
    public GameObject gameOverPanel;      // Panel con TMP Game Over
    public GameObject winPanel;           // Panel con TMP Ganaste

    [Header("Contador de enemigos")]
    public TMP_Text enemyCountText;       // TMP para mostrar cantidad de enemigos
    public int totalEnemies = 5;          // Ajustas en el inspector

    private int enemiesDefeated = 0;
    private bool gameEnded = false;

    void Start()
    {
        UpdateEnemyCount();
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);
    }

    /// <summary>
    /// Llama cuando un enemigo muere
    /// </summary>
    public void EnemyDefeated()
    {
        if (gameEnded) return;

        enemiesDefeated++;
        UpdateEnemyCount();

        if (enemiesDefeated >= totalEnemies)
        {
            WinGame();
        }
    }

    /// <summary>
    /// Llama cuando el jugador muere
    /// </summary>
    public void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        FreezeGame();
    }

    private void WinGame()
    {
        gameEnded = true;

        if (winPanel != null)
            winPanel.SetActive(true);

        FreezeGame();
    }

    private void UpdateEnemyCount()
    {
        if (enemyCountText != null)
        {
            int remaining = Mathf.Max(totalEnemies - enemiesDefeated, 0);
            enemyCountText.text = "Enemigos: " + remaining;
        }
    }

    /// <summary>
    /// Congela todo el juego (jugador, enemigos, animaciones, NavMeshAgents, etc.)
    /// </summary>
    private void FreezeGame()
    {
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Reanuda el juego si quieres
    /// </summary>
    public void UnfreezeGame()
    {
        Time.timeScale = 1f;
    }
}
