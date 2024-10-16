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
        private int _coins;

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
        /// 存档
        /// </summary>
        /// <returns></returns>
        IEnumerator SaveGameCoroutine()
        {
#if UNITY_EDITOR
            Debug.Log("SaveManager: Save Game Start");
#endif
            ES3.Save(RaccoonSaveData.HasSaveData, true);
            yield return null;
            // save unlock items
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
            yield return null;
            // save coins
            ES3.Save(RaccoonSaveData.Coins, GameData.Instance.Coins);
            yield return null;
            // TODO: save tasks
            // TODO: save map data
#if UNITY_EDITOR
            Debug.Log("SaveManager: Save Game Data Succeed.");
#endif
            IsSaveGameSucceed = true;
        }

        public void LoadGame()
        {
            StartCoroutine(LoadGameCoroutine());
        }

        /// <summary>
        /// 加载存档数据
        /// </summary>
        /// <returns></returns>
        IEnumerator LoadGameCoroutine()
        {
#if UNITY_EDITOR
            Debug.Log("SaveManager: Load Game Data Start.");
#endif
            // Load unlock items
            _unlockItemData = ES3.Load<UnlockItemData>(RaccoonSaveData.UnlockItemData);
            yield return null;
            // Load Coins
            _coins = ES3.Load<int>(RaccoonSaveData.Coins, 0);
            yield return null;
#if UNITY_EDITOR
            Debug.Log("SaveManager: Load Game Data Succeed.");
#endif
            IsLoadGameSucceed = true;
        }

        public void InitPlayScene()
        {
            StartCoroutine(InitPlaySceneCoroutine());
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        IEnumerator InitPlaySceneCoroutine()
        {
#if UNITY_EDITOR
            Debug.Log("InitPlayScene");
#endif
            // Unlock items
            foreach (var itemId in _unlockItemData.UnlockItems)
            {
                GameData.Instance.GameProcessManager.UnlockItem(itemId);
            }

            yield return null;
            // Set Coins
            GameData.Instance.SetCoins(_coins);
        }
    }
}