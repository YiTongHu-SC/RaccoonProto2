using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ShowDetailIconUI : MonoBehaviour
    {
        [SerializeField] private string Title;
        [SerializeField] private string Content;
        private DetailUI _detailUI;

        public void ShowDetail()
        {
            _detailUI = GameData.Instance.SpawnShowDetail();
            _detailUI.SetDetail(Title, Content);
        }

        public void CloseDetail()
        {
            if (_detailUI)
            {
                _detailUI.KillSelf();
            }
        }
    }
}