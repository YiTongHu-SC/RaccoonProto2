using System;
using UnityEngine;

namespace HexGrid
{
    [Serializable]
    public struct HexCoordinates
    {
        [SerializeField] private int x, z;
        public Vector3 Position { get; set; }

        public Vector3Int PosInt3
        {
            get { return new Vector3Int(X, Y, Z); }
        }

        public int X
        {
            get { return x; }
        }

        public int Z
        {
            get { return z; }
        }

        public int Y
        {
            get { return -X - Z; }
        }

        public HexCoordinates(int x, int z)
        {
            this.x = x;
            this.z = z;
            Position = new Vector3(
                (x + z * 0.5f) * (HexMetrics.INNER_RADIUS * 2f),
                0,
                z * (HexMetrics.OUTER_RADIUS * 1.5f)
            );
        }

        public static HexCoordinates FromOffsetCoordinates(int x, int z)
        {
            return new HexCoordinates(x - z / 2, z);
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
            var y = -x;
            var offset = position.z / (HexMetrics.OUTER_RADIUS * 3f);
            x -= offset;
            y -= offset;

            var iX = Mathf.RoundToInt(x);
            var iY = Mathf.RoundToInt(y);
            var iZ = Mathf.RoundToInt(-x - y);

            if (iX + iY + iZ == 0) return new HexCoordinates(iX, iZ);

            var dX = Mathf.Abs(x - iX);
            var dY = Mathf.Abs(y - iY);
            var dZ = Mathf.Abs(-x - y - iZ);

            if (dX > dY && dX > dZ)
            {
                iX = -iY - iZ;
            }
            else if (dZ > dY)
            {
                iZ = -iX - iY;
            }

            return new HexCoordinates(iX, iZ);
        }
    }
}