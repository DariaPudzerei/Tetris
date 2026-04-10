using UnityEngine;
using UnityEngine.Tilemaps;

namespace Tetris
{
    public class Board : MonoBehaviour
    {
        public Tilemap tilemap { get; private set; }
        public Piece activePiece { get; private set; }

        public TetrominoData[] tetrominoes;
        public Vector2Int boardSize = new Vector2Int(10, 20);
        public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);
        public GameOverUI gameOverUI;
       
        private TetrominoData nextTetrominoData;
        public RectInt Bounds
        {
            get
            {
                Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
                return new RectInt(position, boardSize);
            }
        }

        private void Awake()
        {
            tilemap = GetComponentInChildren<Tilemap>();
            activePiece = GetComponentInChildren<Piece>();
        }

        private void Start()
        {
            PrepareNextPiece();
            SpawnPiece();
        }

        private void PrepareNextPiece()
        {
            int random = Random.Range(0, tetrominoes.Length);
            nextTetrominoData = tetrominoes[random];
            nextTetrominoData.Initialize();

        }

        public void SpawnPiece()
        {
            TetrominoData data = nextTetrominoData;

            activePiece.Initialize(this, spawnPosition, data);

            if (IsValidPosition(activePiece, spawnPosition))
            {
                Set(activePiece);
            }
            else
            {
                GameOver();
                return;
            }

            PrepareNextPiece();
        }

        public void GameOver()
        {
            tilemap.ClearAllTiles();
            gameOverUI.ShowGameOver();
        }

        public void Set(Piece piece)
        {
            for (int i = 0; i < piece.cells.Length; i++)
            {
                Vector3Int tilePosition = piece.cells[i] + piece.position;
                tilemap.SetTile(tilePosition, piece.data.tile);
            }
        }

        public void Clear(Piece piece)
        {
            for (int i = 0; i < piece.cells.Length; i++)
            {
                Vector3Int tilePosition = piece.cells[i] + piece.position;
                tilemap.SetTile(tilePosition, null);
            }
        }

        public bool IsValidPosition(Piece piece, Vector3Int position)
        {
            RectInt bounds = Bounds;

            for (int i = 0; i < piece.cells.Length; i++)
            {
                Vector3Int tilePosition = piece.cells[i] + position;

                if (!bounds.Contains((Vector2Int)tilePosition))
                    return false;

                if (tilemap.HasTile(tilePosition))
                    return false;
            }

            return true;
        }

        public void ClearLines()
        {
            RectInt bounds = Bounds;
            int row = bounds.yMin;
            int linesCleared = 0;

            while (row < bounds.yMax)
            {
                if (IsLineFull(row))
                {
                    LineClear(row);
                    linesCleared++;
                }
                else
                {
                    row++;
                }
            }

            if (linesCleared > 0)
            {
                ScoreManager.Instance.AddLines(linesCleared);
            }
        }

        private bool IsLineFull(int row)
        {
            RectInt bounds = Bounds;

            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row, 0);
                if (!tilemap.HasTile(position))
                    return false;
            }

            return true;
        }

        private void LineClear(int row)
        {
            RectInt bounds = Bounds;

            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, null);
            }

            while (row < bounds.yMax)
            {
                for (int col = bounds.xMin; col < bounds.xMax; col++)
                {
                    Vector3Int position = new Vector3Int(col, row + 1, 0);
                    TileBase above = tilemap.GetTile(position);

                    position = new Vector3Int(col, row, 0);
                    tilemap.SetTile(position, above);
                }

                row++;
            }
        }
    }
}
