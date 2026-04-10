using UnityEngine;
using TMPro;

namespace Tetris
{
    public class HUD : MonoBehaviour
    {
        public TextMeshProUGUI hudText;

        private void Update()
        {
            if (ScoreManager.Instance != null)
            {
                hudText.text = "Очки: " + ScoreManager.Instance.Score +
                               "\nРівень: " + ScoreManager.Instance.Level +
                               "\nЛіній: " + ScoreManager.Instance.Lines;
            }
        }
    }
}