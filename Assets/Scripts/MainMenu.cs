using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Tetris
{
    public class MainMenu : MonoBehaviour
    {
        public TextMeshProUGUI titleText;

        private void Start()
        {
            titleText.text = "TETRIS";
        }

        public void PlayGame()
        {
            SceneManager.LoadScene("GameScene");
        }

        public void OpenLeaderboard()
        {
            SceneManager.LoadScene("LeaderboardScene");
        }
    }
}