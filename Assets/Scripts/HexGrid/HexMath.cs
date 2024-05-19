using UnityEngine;

namespace Raccoon.Grid
{
    public static class HexMath
    {
        public static int Distance(HexCoordinates coord1, HexCoordinates coord2)
        {
            return Mathf.Max(Mathf.Abs(coord1.X - coord2.X),
                Mathf.Abs(coord1.Y - coord2.Y),
                Mathf.Abs(coord1.Z - coord2.Z));
        }

        public static int Length(HexCoordinates coordinates)
        {
            return (Mathf.Abs(coordinates.X) + Mathf.Abs(coordinates.Y) + Mathf.Abs(coordinates.Z)) / 2;
        }
    }
}