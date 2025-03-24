using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LoadGameSocketUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI Title;
        [SerializeField] private TextMeshProUGUI DurationTimeText;
        [SerializeField] private TextMeshProUGUI CreateTimeText;
        [SerializeField] private TextMeshProUGUI SavingTimeText;
        [SerializeField] private GameObject CheckImage;
        public bool IsAlive { get; private set; }
        private long _savingID;
        private Button _button;
        private LoadGameContentUI Owner { get; set; }

        public void SetOwner(LoadGameContentUI loadGameContentUI)
        {
            Owner = loadGameContentUI;
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnSpawn()
        {
            IsAlive = true;
        }

        public void OnDespawn()
        {
        }

        public void SetSavingData(SavingFileData savingFileData)
        {
            _savingID = savingFileData.FileID;
            Title.text = savingFileData.FileName;
            CreateTimeText.text = savingFileData.CreateFileTime;
            SavingTimeText.text = savingFileData.SavingFileTime;
            var duration = $"{(savingFileData.PlayDuration / 60f / 60f):F1} h";
            DurationTimeText.text = duration;
        }

        public void OnSelect()
        {
            if (!IsAlive) return;
            Owner.SelectSaving(this);
            GameData.Instance.SaveManager.SetSavingID(_savingID);
            Debug.Log("OnSelect LoadGameSocket");
        }

        public void ShowSelect()
        {
            _button.Select();
        }

        public void OnDelete()
        {
            OnSelect();
            Owner.ShowConfirmDelete();
        }

        public void DeleteFile()
        {
            GameData.Instance.SaveManager.RemoveFile(_savingID);
            Remove();
        }

        public void Remove()
        {
            if (!IsAlive) return;
            IsAlive = false;
            LeanPool.Despawn(this);
        }

        public void SetCheckShow(bool isShow)
        {
            CheckImage.SetActive(isShow);
        }
    }
}