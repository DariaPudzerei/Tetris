using UnityEngine;

namespace Tetris
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public int Score { get; private set; }
        public int Level { get; private set; }
        public int Lines { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void AddLines(int linesCleared)
        {
            Lines += linesCleared;

            switch (linesCleared)
            {
                case 1: Score += 100 * (Level + 1); break;
                case 2: Score += 300 * (Level + 1); break;
                case 3: Score += 500 * (Level + 1); break;
                case 4: Score += 800 * (Level + 1); break;
            }

            Level = Lines / 10;
        }

        public void Reset()
        {
            Score = 0;
            Level = 0;
            Lines = 0;
        }
    }
}
