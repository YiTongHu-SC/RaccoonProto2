using I2.Loc;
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
        [SerializeField] private GameObject ModelCardPack;
        [SerializeField] private Localize LocalizeCommon;
        [SerializeField] private Localize LocalizeUnCommon;
        [SerializeField] private Localize LocalizeRare;
        [SerializeField] private Localize LocalizeContentCardPack;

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
                            LocalizeCommon.Term = itemData.Description;
                            break;
                        case ItemQuality.UnCommon:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(true);
                            ModelRare.SetActive(false);
                            LocalizeUnCommon.Term = itemData.Description;
                            break;
                        case ItemQuality.Rare:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(true);
                            LocalizeRare.Term = itemData.Description;
                            break;
                        default:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(true);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(false);
                            LocalizeCommon.Term = itemData.Description;
                            break;
                    }

                    break;
                case ItemType.CardPack:
                    LocalizeContentCardPack.Term = itemData.Description;
                    break;
            }
        }
    }
}