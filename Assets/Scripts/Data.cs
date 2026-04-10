
using System.Collections.Generic;
using UnityEngine;
namespace Tetris
{
    public static class Data
    {
        public static readonly float[] RotationMatrix = { 0, 1, -1, 0 };

        public static readonly Dictionary<Tetromino, Vector2Int[]> Cells = new Dictionary<Tetromino, Vector2Int[]>()
        {
            { Tetromino.I, new Vector2Int[] { new(-1, 1), new(0, 1), new(1, 1), new(2, 1) } },
            { Tetromino.O, new Vector2Int[] { new(0, 1), new(1, 1), new(0, 0), new(1, 0) } },
            { Tetromino.T, new Vector2Int[] { new(-1, 0), new(0, 0), new(1, 0), new(0, 1) } },
            { Tetromino.S, new Vector2Int[] { new(-1, 0), new(0, 0), new(0, 1), new(1, 1) } },
            { Tetromino.Z, new Vector2Int[] { new(-1, 1), new(0, 1), new(0, 0), new(1, 0) } },
            { Tetromino.J, new Vector2Int[] { new(-1, 1), new(-1, 0), new(0, 0), new(1, 0) } },
            { Tetromino.L, new Vector2Int[] { new(1, 1), new(-1, 0), new(0, 0), new(1, 0) } },
        };

        public static readonly Dictionary<Tetromino, Vector2Int[,]> WallKicks = new Dictionary<Tetromino, Vector2Int[,]>()
        {
            { Tetromino.I, new Vector2Int[,] {
                { new(0,0), new(-2,0), new(1,0), new(-2,-1), new(1,2) },
                { new(0,0), new(2,0), new(-1,0), new(2,1), new(-1,-2) },
                { new(0,0), new(-1,0), new(2,0), new(-1,2), new(2,-1) },
                { new(0,0), new(1,0), new(-2,0), new(1,-2), new(-2,1) },
                { new(0,0), new(2,0), new(-1,0), new(2,1), new(-1,-2) },
                { new(0,0), new(-2,0), new(1,0), new(-2,-1), new(1,2) },
                { new(0,0), new(1,0), new(-2,0), new(1,-2), new(-2,1) },
                { new(0,0), new(-1,0), new(2,0), new(-1,2), new(2,-1) },
            }},
            { Tetromino.O, new Vector2Int[,] {
                { new(0,0) }, { new(0,0) }, { new(0,0) }, { new(0,0) },
                { new(0,0) }, { new(0,0) }, { new(0,0) }, { new(0,0) },
            }},
            { Tetromino.T, new Vector2Int[,] {
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
            }},
            { Tetromino.S, new Vector2Int[,] {
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
            }},
            { Tetromino.Z, new Vector2Int[,] {
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
            }},
            { Tetromino.J, new Vector2Int[,] {
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
            }},
            { Tetromino.L, new Vector2Int[,] {
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(1,0), new(1,1), new(0,-2), new(1,-2) },
                { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
                { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
                { new(0,0), new(1,0), new(1,-1), new(0,2), new(1,2) },
            }},
        };
    }
}
