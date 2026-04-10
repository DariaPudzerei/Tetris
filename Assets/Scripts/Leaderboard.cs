using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

namespace Tetris
{
    public class Leaderboard : MonoBehaviour
    {
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI leaderboardText;

        private const int MaxEntries = 10;

        private void Start()
        {
            titleText.text = "ÒÀÁËÈÖß Ë²ÄÅĞ²Â";
            DisplayLeaderboard();
        }

        private void DisplayLeaderboard()
        {
            List<int> scores = GetScores();

            if (scores.Count == 0)
            {
                leaderboardText.text = "Ùå íåìàº ğåçóëüòàò³â!";
                return;
            }

            string text = "";
            for (int i = 0; i < scores.Count; i++)
            {
                text += $"{i + 1}. {scores[i]}\n";
            }

            leaderboardText.text = text;
        }

        public static void SaveScore(int score)
        {
            List<int> scores = GetScores();
            scores.Add(score);
            scores.Sort((a, b) => b.CompareTo(a));

            if (scores.Count > MaxEntries)
                scores.RemoveRange(MaxEntries, scores.Count - MaxEntries);

            for (int i = 0; i < scores.Count; i++)
            {
                PlayerPrefs.SetInt("Score_" + i, scores[i]);
            }

            PlayerPrefs.SetInt("ScoreCount", scores.Count);
            PlayerPrefs.Save();
        }

        public static List<int> GetScores()
        {
            List<int> scores = new List<int>();
            int count = PlayerPrefs.GetInt("ScoreCount", 0);

            for (int i = 0; i < count; i++)
            {
                scores.Add(PlayerPrefs.GetInt("Score_" + i, 0));
            }

            return scores;
        }

        public void GoToMenu()
        {
            SceneManager.LoadScene("MenuScene");
        }
    }
}
