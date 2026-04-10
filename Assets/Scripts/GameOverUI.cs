using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Tetris
{
    public class GameOverUI : MonoBehaviour
    {
        public GameObject gameOverPanel;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI scoreText;

        private void Start()
        {
            gameOverPanel.SetActive(false);
        }
        public void ShowGameOver()
        {
            gameOverPanel.SetActive(true);
            titleText.text = "GAME OVER";
            scoreText.text = "Рахунок: " + ScoreManager.Instance.Score +
                             "\nРівень: " + ScoreManager.Instance.Level +
                             "\nЛіній: " + ScoreManager.Instance.Lines;

            Leaderboard.SaveScore(ScoreManager.Instance.Score);
        }

        public void RestartGame()
        {
            ScoreManager.Instance.Reset();
            SceneManager.LoadScene("GameScene");
        }

        public void GoToMenu()
        {
            ScoreManager.Instance.Reset();
            SceneManager.LoadScene("MenuScene");
        }
    }
}
