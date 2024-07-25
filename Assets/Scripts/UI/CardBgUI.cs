using Raccoon.Core;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CardBgUI : MonoBehaviour
    {
        [SerializeField] private GameObject ModelCommon;
        [SerializeField] private GameObject ModelUnCommon;
        [SerializeField] private GameObject ModelRare;
        [SerializeField] private TextMeshProUGUI ContentCommon;
        [SerializeField] private TextMeshProUGUI ContentUnCommon;
        [SerializeField] private TextMeshProUGUI ContentRare;

        public void SetCard(ItemData itemData)
        {
            Debug.Log($"set card {itemData.Quality}");
            switch (itemData.Quality)
            {
                case ItemQuality.Common:
                    ModelCommon.SetActive(true);
                    ModelUnCommon.SetActive(false);
                    ModelRare.SetActive(false);
                    ContentCommon.SetText(itemData.Description);
                    break;
                case ItemQuality.UnCommon:
                    ModelCommon.SetActive(false);
                    ModelUnCommon.SetActive(true);
                    ModelRare.SetActive(false);
                    ContentUnCommon.SetText(itemData.Description);
                    break;
                case ItemQuality.Rare:
                    ModelCommon.SetActive(false);
                    ModelUnCommon.SetActive(false);
                    ModelRare.SetActive(true);
                    ContentRare.SetText(itemData.Description);
                    break;
                default:
                    ModelCommon.SetActive(true);
                    ModelUnCommon.SetActive(false);
                    ModelRare.SetActive(false);
                    ContentCommon.SetText(itemData.Description);
                    break;
            }
        }
    }
}