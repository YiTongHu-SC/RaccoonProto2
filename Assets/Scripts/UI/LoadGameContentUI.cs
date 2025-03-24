using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [ExecuteAlways]
    public class LoadGameContentUI : MonoBehaviour
    {
        [SerializeField] private float ContentHeight;

        [SerializeField] private float ContentHeightAddon;

        // [SerializeField] private Button StartGameButton;
        [SerializeField] private PanelSettingUI ConfirmDeletePanel;
        private RectTransform _rectTransform;
        private List<LoadGameSocketUI> _loadGameSocketUis;
        private LoadGameSocketUI _selectSaving;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _loadGameSocketUis = new List<LoadGameSocketUI>();
        }

        private void Update()
        {
            var sizeDelta = _rectTransform.sizeDelta;
            sizeDelta.y = ContentHeight * _rectTransform.childCount + ContentHeightAddon;
            _rectTransform.sizeDelta = sizeDelta;
            if (_selectSaving && _selectSaving.IsAlive)
            {
                _selectSaving.ShowSelect();
            }
        }

        public void ShowSavings()
        {
            var sortingFiles = GameData.Instance.SaveManager.SavingFileDataDict.Values.ToList();
            sortingFiles.Sort(((s2, s1) => (int)(s1.SavingFileTimeStamp - s2.SavingFileTimeStamp)));
            foreach (var sValue in sortingFiles)
            {
                var loadGameSocketUI = GameData.Instance.SpawnLoadGameSocketUI(sValue, this.transform);
                loadGameSocketUI.SetOwner(this);
                _loadGameSocketUis.Add(loadGameSocketUI);
            }

            _selectSaving = _loadGameSocketUis[0];
            _selectSaving.OnSelect();
        }

        public void Close()
        {
            foreach (var loadGameSocketUi in _loadGameSocketUis)
            {
                loadGameSocketUi.Remove();
            }

            _loadGameSocketUis.Clear();
        }

        public void SelectSaving(LoadGameSocketUI socketUI)
        {
            _selectSaving = socketUI;
            foreach (var loadGameUi in _loadGameSocketUis)
            {
                loadGameUi.SetCheckShow(false);
            }

            _selectSaving.SetCheckShow(true);
        }

        public void ShowConfirmDelete()
        {
            ConfirmDeletePanel.Open();
        }

        public void ConfirmDelete()
        {
            _selectSaving.DeleteFile();
            ConfirmDeletePanel.Close();
        }
    }
}