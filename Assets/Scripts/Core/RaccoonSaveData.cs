using System.Collections.Generic;

namespace Raccoon.Core
{
    public class UnlockItemData
    {
        public List<int> UnlockItems = new();
    }

    public static class RaccoonSaveData
    {
        public const string HasSaveData = "HasSaveData";
        public const string UnlockItemData = "UnlockItemData";
    }
}