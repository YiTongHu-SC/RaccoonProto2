using System.Collections;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class SaveManager : MonoBehaviour
    {
        public bool IsLoadGameSucceed { get; private set; }
        public bool IsSaveGameSucceed { get; private set; }
        private UnlockItemData _unlockItemData;

        private void Awake()
        {
            GameData.Instance.RegisterSaveManager(this);
        }

        private void Start()
        {
            IsLoadGameSucceed = false;
            IsSaveGameSucceed = false;
        }

        public void EnterPlay()
        {
            IsSaveGameSucceed = false;
        }

        public void SaveGame()
        {
            StartCoroutine(SaveGameCoroutine());
        }

        /// <summary>
        /// 游戏存档
        /// </summary>
        /// <returns></returns>
        IEnumerator SaveGameCoroutine()
        {
            // TODO: 存档携程
            Debug.Log("SaveManager: Save Game Start");
            ES3.Save(RaccoonSaveData.HasSaveData, true);
            yield return null;
            var unlockItemData = new UnlockItemData();
            unlockItemData.UnlockItems.Clear();
            foreach (var itemStatusData in GameData.Instance.GameProcessManager.ItemStatusData.Values)
            {
                if (itemStatusData.UnlockStatus == ItemUnlockStatus.Unlocked)
                {
                    unlockItemData.UnlockItems.Add(itemStatusData.ItemID);
                }
            }

            ES3.Save(RaccoonSaveData.UnlockItemData, unlockItemData);
            Debug.Log("SaveManager: Save Game Data Succeed.");
            IsSaveGameSucceed = true;
        }

        public void LoadGame()
        {
            StartCoroutine(LoadGameCoroutine());
        }

        IEnumerator LoadGameCoroutine()
        {
            // TODO: 加载携程
            Debug.Log("SaveManager: Load Game Data Start.");
            _unlockItemData = ES3.Load<UnlockItemData>(RaccoonSaveData.UnlockItemData);
            yield return null;
            Debug.Log("SaveManager: Load Game Data Succeed.");
            IsLoadGameSucceed = true;
        }

        public void InitPlayScene()
        {
            Debug.Log("InitPlayScene");
            foreach (var itemId in _unlockItemData.UnlockItems)
            {
                GameData.Instance.GameProcessManager.UnlockItem(itemId);
            }
        }
    }
}