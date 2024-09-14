using I2.Loc;
using Raccoon.Core;
using Raccoon.Singletons;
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
        [SerializeField] private Localize LocalizeContent;
        [SerializeField] private LocalizationParamsManager LocalizeContentParamsManager;

        public void SetCard(ItemData itemData)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemData.ItemID);
            LocalizeContent.Term = itemData.Description;
            LocalizeContentParamsManager.SetParameterValue("Par_0", $"{parameters.Parameter0}");
            LocalizeContentParamsManager.SetParameterValue("Par_1", $"{parameters.Parameter1}");
            LocalizeContentParamsManager.SetParameterValue("Par_2", $"{parameters.Parameter2}");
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
                            break;
                        case ItemQuality.UnCommon:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(true);
                            ModelRare.SetActive(false);
                            break;
                        case ItemQuality.Rare:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(false);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(true);
                            break;
                        default:
                            ModelLand.SetActive(false);
                            ModelCommon.SetActive(true);
                            ModelUnCommon.SetActive(false);
                            ModelRare.SetActive(false);
                            break;
                    }

                    break;
                case ItemType.CardPack:
                    break;
            }
        }
    }
}