using System.Collections.Generic;
using UnityEngine;

namespace Matrix.Tools
{
    public static class MathExtension
    {
        public static void Shuffle<T>(this IList<T> ts)
        {
            var count = ts.Count;
            var last = count - 1;
            for (var i = 0; i < last; ++i)
            {
                var r = Random.Range(i, count);
                (ts[i], ts[r]) = (ts[r], ts[i]);
            }
        }

        public static float Remap(this float val, float from0, float from1, float to0, float to1)
        {
             return to0 + (to1 - to0) * (val - from0) / (from1 - from0);
        }
    }
}