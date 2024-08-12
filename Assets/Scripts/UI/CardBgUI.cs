using Raccoon.Core;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CardBgUI : MonoBehaviour
    {
        [SerializeField] private GameObject ModelLand;
        [SerializeField] private GameObject ModelCommon;
        [SerializeField] private GameObject ModelUnCommon;
        [SerializeField] private GameObject ModelRare;
        [SerializeField] private TextMeshProUGUI ContentLand;
        [SerializeField] private TextMeshProUGUI ContentCommon;
        [SerializeField] private TextMeshProUGUI ContentUnCommon;
        [SerializeField] private TextMeshProUGUI ContentRare;
        [SerializeField] private GameObject ModelCardPack;
        [SerializeField] private TextMeshProUGUI ContentCardPack;

        public void SetCard(ItemData itemData)
        {
            switch (itemData.ItemType)
            {
                // case ItemType.Land:
                //     ModelLand.SetActive(true);
                //     ModelCommon.SetActive(false);
                //     ModelUnCommon.SetActive(false);
                //     ModelRare.SetActive(false);
                //     ContentLand.SetText(itemData.Description);
                //     break;
                case ItemType.Building:
                    switch (itemData.Quality)
                    {
                        case ItemQuality.Common:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(true);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(false);
                            ContentCommon.SetText(itemData.Description);
                            break;
                        case ItemQuality.UnCommon:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(true);
                            ModelRare.SetActive(false);
                            ContentUnCommon.SetText(itemData.Description);
                            break;
                        case ItemQuality.Rare:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(true);
                            ContentRare.SetText(itemData.Description);
                            break;
                        default:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(true);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(false);
                            ContentCommon.SetText(itemData.Description);
                            break;
                    }

                    break;
                case ItemType.CardPack:
                    ContentCardPack.SetText(itemData.Description);
                    break;
            }
        }
    }
}