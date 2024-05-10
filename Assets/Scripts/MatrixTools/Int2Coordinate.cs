using Unity.Mathematics;
using UnityEngine;

namespace MatrixTools
{
    public class Int2Cell
    {
        public Vector2 Center;
        public Vector2Int Coord;
    }

    public static class Int2Coordinate
    {
        public static int Scale = 1;
        public static int BoardX = 10;
        public static int BoardY = 10;

        public static void SetScale(int s, int bx, int by)
        {
            Scale = s;
            BoardX = bx;
            BoardY = by;
        }

        public static Vector2Int Vector2ToCoord(Vector2 pos)
        {
            var vecPos = new Vector2Int(Mathf.RoundToInt(pos.x / Scale), Mathf.RoundToInt(pos.y / Scale));
            vecPos.x = Mathf.Clamp(vecPos.x, -BoardX, BoardX);
            vecPos.y = Mathf.Clamp(vecPos.y, -BoardY, BoardY);
            return vecPos;
        }
    }
}