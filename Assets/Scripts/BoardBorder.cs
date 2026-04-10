using UnityEngine;
using UnityEngine.Tilemaps;

namespace Tetris
{
    public class BoardBorder : MonoBehaviour
    {
        public Tilemap borderTilemap;
        public Tile borderTile;
        public Vector2Int boardSize = new Vector2Int(10, 20);

        private void Start()
        {
            DrawBorder();
        }

        private void DrawBorder()
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);

            for (int x = position.x - 1; x <= position.x + boardSize.x; x++)
            {
                SetTile(x, position.y - 1);
                SetTile(x, position.y + boardSize.y);
            }

            for (int y = position.y - 1; y <= position.y + boardSize.y; y++)
            {
                SetTile(position.x - 1, y);
                SetTile(position.x + boardSize.x, y);
            }
        }

        private void SetTile(int x, int y)
        {
            borderTilemap.SetTile(new Vector3Int(x, y, 0), borderTile);
        }
    }
}