using System;
using UnityEngine;

namespace Raccoon.Grid
{
    [Serializable]
    public struct HexCoordinates
    {
        [SerializeField] private int x, y;
        public Vector3 Position { get; set; }

        public Vector3Int PosInt3
        {
            get { return new Vector3Int(X, Y, Z); }
        }

        public int InverseX => X + Y / 2;
        public int InverseY => Y;

        public int X
        {
            get { return x; }
        }

        public int Y
        {
            get { return y; }
        }

        public int Z
        {
            get { return -X - Y; }
        }

        public HexCoordinates(int x, int y)
        {
            this.x = x;
            this.y = y;
            Position = new Vector3(
                (x + y * 0.5f) * (HexMetrics.INNER_RADIUS * 2f),
                y * (HexMetrics.OUTER_RADIUS * 1.5f),
                0
            );
        }

        public static HexCoordinates FromOffsetCoordinates(int x, int y)
        {
            return new HexCoordinates(x - y / 2, y);
        }

        public override string ToString()
        {
            return "(" + X.ToString() + ", " + Y.ToString() + ", " + Z.ToString() + ")";
        }

        public string ToStringOnSeparateLines()
        {
            return X.ToString() + "\n" + Y.ToString() + "\n" + Z.ToString();
        }

        public static HexCoordinates FromPosition(Vector3 position)
        {
            var x = position.x / (HexMetrics.INNER_RADIUS * 2f);
            var z = -x;
            var offset = position.y / (HexMetrics.OUTER_RADIUS * 3f);
            x -= offset;
            z -= offset;

            var iX = Mathf.RoundToInt(x);
            var iZ = Mathf.RoundToInt(z);
            var iY = Mathf.RoundToInt(-x - z);

            if (iX + iY + iZ == 0) return new HexCoordinates(iX, iY);

            var dX = Mathf.Abs(x - iX);
            var dZ = Mathf.Abs(z - iZ);
            var dY = Mathf.Abs(-x - z - iY);

            if (dX > dZ && dX > dY)
            {
                iX = -iY - iZ;
            }
            else if (dY > dZ)
            {
                iY = -iX - iZ;
            }

            return new HexCoordinates(iX, iY);
        }

        public override bool Equals(object obj)
        {
            if (obj is HexCoordinates coord)
            {
                return coord.X == this.X && coord.Y == this.Y && coord.Z == this.Z;
            }

            return false;
        }
    }
}