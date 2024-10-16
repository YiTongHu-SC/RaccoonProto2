using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class SaveManager : MonoBehaviour
    {
        public bool IsLoadGameSucceed { get; private set; }
        public bool IsSaveGameSucceed { get; private set; }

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
            // TODO: 保存游戏存档数据
            // TODO: 存档携程
            Debug.Log("SaveManager Save Game Data Succeed.");
            ES3.Save(RaccoonSaveData.HasSaveData, true);
            IsSaveGameSucceed = true;
        }

        public void LoadGame()
        {
            // TODO: 价值游戏存档数据
            // TODO: 加载携程
            Debug.Log("SaveManager Load Game Data Succeed.");
            IsLoadGameSucceed = true;
        }
    }
}