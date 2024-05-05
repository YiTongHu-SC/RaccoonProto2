using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public enum BlockType
    {
        None,
        FarmLand,
        Seed
    }

    public class BlockBrushUI : MonoBehaviour
    {
        [SerializeField] private BlockType BlockType;

        public void OnChoose()
        {
            GameData.Instance.CurrentBrush = BlockType;
        }
    }
}