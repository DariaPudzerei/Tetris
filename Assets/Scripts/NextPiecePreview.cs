using UnityEngine;
using UnityEngine.Tilemaps;

namespace Tetris
{
    public class NextPiecePreview : MonoBehaviour
    {
        public Tilemap previewTilemap;
        private TetrominoData nextPiece;

        public void SetNextPiece(TetrominoData data)
        {
            previewTilemap.ClearAllTiles();
            nextPiece = data;
            nextPiece.Initialize();

            for (int i = 0; i < nextPiece.cells.Length; i++)
            {
                Vector3Int pos = new Vector3Int(nextPiece.cells[i].x, nextPiece.cells[i].y, 0);
                previewTilemap.SetTile(pos, nextPiece.tile);
            }
        }
    }
}