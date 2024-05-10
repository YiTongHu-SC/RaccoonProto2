using MatrixTools;
using UnityEngine;

namespace Raccoon.Core
{
    public class Work : MonoBehaviour
    {
        public Int2Cell CurrentCell { get; private set; }

        public void SetPos()
        {
            transform.position = CurrentCell.Center;
        }

        public void SetCurrent(Int2Cell cell)
        {
            CurrentCell = cell;
        }
    }
}