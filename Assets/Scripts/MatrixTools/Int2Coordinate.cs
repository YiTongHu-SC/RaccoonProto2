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

        public static void SetScale(int s)
        {
            Scale = s;
        }

        public static Vector2Int Vector2ToCoord(Vector2 pos)
        {
            return new Vector2Int(Mathf.RoundToInt(pos.x / Scale), Mathf.RoundToInt(pos.y / Scale));
        }
    }
}