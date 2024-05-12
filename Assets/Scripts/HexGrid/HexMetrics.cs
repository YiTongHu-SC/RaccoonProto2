using UnityEngine;

namespace Raccoon.Grid
{
    public static class HexMetrics
    {
        public const float OUTER_RADIUS = 0.5f;
        public const float INNER_RADIUS = OUTER_RADIUS * 0.866025404f;

        public static Vector3[] Corners;

        static HexMetrics()
        {
            Corners = new[]
            {
                new Vector3(0f, OUTER_RADIUS, 0),
                new Vector3(INNER_RADIUS, 0.5f * OUTER_RADIUS, 0),
                new Vector3(INNER_RADIUS, -0.5f * OUTER_RADIUS, 0),
                new Vector3(0f, -OUTER_RADIUS, 0),
                new Vector3(-INNER_RADIUS, -0.5f * OUTER_RADIUS, 0),
                new Vector3(-INNER_RADIUS, 0.5f * OUTER_RADIUS, 0),
                new Vector3(0f, OUTER_RADIUS, 0)
            };
        }
    }
}