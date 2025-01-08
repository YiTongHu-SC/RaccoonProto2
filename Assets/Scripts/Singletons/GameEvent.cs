using Matrix;
using Matrix.Events;
using Matrix.Tools;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameEvent", menuName = "Singleton/GameEvent", order = 0)]
    public class GameEvent : SingletonScriptableObject<GameEvent>
    {
        public VoidEventChannelSo CellUpdateEvent;
        public VoidEventChannelSo OnPlayStartEvent;
        public VoidEventChannelSo OnEnterLoadingEvent;
        public VoidEventChannelSo GameStartEnterEvent;
        public CellHoldEventChannelSo TouchCellEvent;
        public CellHoldEventChannelSo ClickCellEvent0;
        public CellHoldEventChannelSo ClickCellEvent1;
        public StrEventChannelSo ShowTipEvent;
        public IntLongEventChannelSo GetFoodEvent;
        public IntEventChannelSo ItemUnlockEvent;
        public VoidEventChannelSo ChooseCardEvent;
        public VoidEventChannelSo PlaceDoneEvent;
        public VoidEventChannelSo DayStartEvent;
        public VoidEventChannelSo NightStartEvent;
        public VoidEventChannelSo OnPurchaseCardPack;
        public VoidEventChannelSo OnPlayPlaceEvent;
        public SoundEffectEventChannelSo SoundEffectEvent;
        public VoidEventChannelSo OnStaminaRunOut;
        public VoidEventChannelSo OnStaminaFull;
        public CellHoldEventChannelSo OnPawnDespawn;
        public VoidEventChannelSo OnGameInit;
        public VoidEventChannelSo OnGameSaving;
        public VoidEventChannelSo OnEnterMainEvent;
        public VoidEventChannelSo RainStartEvent;
        public VoidEventChannelSo RainStopEvent;
        public VoidEventChannelSo ThunderEvent;
        public VoidEventChannelSo OnTaskOpenEvent;
        public IntEventChannelSo UpdateBuildingsEvent;
        public IntEventChannelSo UpdateUnLockItemsEvent;
        public IntEventChannelSo UpdateCollectAnimalsEvent;
        public VoidEventChannelSo UpdateTouchAnimalEvent;
        public VoidEventChannelSo UpdateAttackBirdEvent;
        public LongEventChannelSo UpdateCoinsEvent;
        public LongEventChannelSo UpdateProduceCoinsEvent;
        public VoidEventChannelSo ResetAchievementStatEvent;
        public VoidEventChannelSo OnClickAnimalEvent;
        // public VoidEventChannelSo OnClickDeleteEvent;

        public override void Init()
        {
        }

        private void SetResourceEvent()
        {
            // Load In Assets
            CellUpdateEvent = Resources.Load<VoidEventChannelSo>("EventChannels/CellUpdateEvent");
            OnPlayStartEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnPlayStartEvent");
            OnEnterLoadingEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnEnterLoadingEvent");
            GameStartEnterEvent = Resources.Load<VoidEventChannelSo>("EventChannels/GameStartEnterEvent");
            TouchCellEvent = Resources.Load<CellHoldEventChannelSo>("EventChannels/TouchCellEvent");
            ClickCellEvent0 = Resources.Load<CellHoldEventChannelSo>("EventChannels/ClickCellEvent0");
            ClickCellEvent1 = Resources.Load<CellHoldEventChannelSo>("EventChannels/ClickCellEvent1");
            ShowTipEvent = Resources.Load<StrEventChannelSo>("EventChannels/ShowTipEvent");
            GetFoodEvent = Resources.Load<IntLongEventChannelSo>("EventChannels/GetFoodEvent");
            ItemUnlockEvent = Resources.Load<IntEventChannelSo>("EventChannels/ItemUnlockEvent");
            ChooseCardEvent = Resources.Load<VoidEventChannelSo>("EventChannels/ChooseCardEvent");
            PlaceDoneEvent = Resources.Load<VoidEventChannelSo>("EventChannels/PlaceDoneEvent");
            DayStartEvent = Resources.Load<VoidEventChannelSo>("EventChannels/DayStartEvent");
            NightStartEvent = Resources.Load<VoidEventChannelSo>("EventChannels/NightStartEvent");
            OnPurchaseCardPack = Resources.Load<VoidEventChannelSo>("EventChannels/OnPurchaseCardPack");
            SoundEffectEvent = Resources.Load<SoundEffectEventChannelSo>("EventChannels/SoundEffectEvent");
            OnPlayPlaceEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnPlayPlaceEvent");
            OnStaminaRunOut = Resources.Load<VoidEventChannelSo>("EventChannels/OnStaminaRunOut");
            OnStaminaFull = Resources.Load<VoidEventChannelSo>("EventChannels/OnStaminaFull");
            OnPawnDespawn = Resources.Load<CellHoldEventChannelSo>("EventChannels/OnPawnDespawn");
            OnGameInit = Resources.Load<VoidEventChannelSo>("EventChannels/OnGameInitEvent");
            OnGameSaving = Resources.Load<VoidEventChannelSo>("EventChannels/OnGameSavingEvent");
            OnEnterMainEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnEnterMainEvent");
            RainStartEvent = Resources.Load<VoidEventChannelSo>("EventChannels/RainStartEvent");
            RainStopEvent = Resources.Load<VoidEventChannelSo>("EventChannels/RainStopEvent");
            ThunderEvent = Resources.Load<VoidEventChannelSo>("EventChannels/ThunderEvent");
            OnTaskOpenEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnTaskOpenEvent");
            UpdateBuildingsEvent = Resources.Load<IntEventChannelSo>("EventChannels/UpdateBuildingsEvent");
            UpdateUnLockItemsEvent = Resources.Load<IntEventChannelSo>("EventChannels/UpdateUnLockItemsEvent");
            UpdateCollectAnimalsEvent = Resources.Load<IntEventChannelSo>("EventChannels/UpdateCollectAnimalsEvent");
            UpdateTouchAnimalEvent = Resources.Load<VoidEventChannelSo>("EventChannels/UpdateTouchAnimalEvent");
            UpdateAttackBirdEvent = Resources.Load<VoidEventChannelSo>("EventChannels/UpdateAttackBirdEvent");
            UpdateCoinsEvent = Resources.Load<LongEventChannelSo>("EventChannels/UpdateCoinsEvent");
            UpdateProduceCoinsEvent = Resources.Load<LongEventChannelSo>("EventChannels/UpdateProduceCoinsEvent");
            ResetAchievementStatEvent = Resources.Load<VoidEventChannelSo>("EventChannels/ResetAchievementStatEvent");
            OnClickAnimalEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnClickAnimalEvent");
            // OnClickDeleteEvent = Resources.Load<VoidEventChannelSo>("EventChannels/OnClickDeleteEvent");
        }

#if UNITY_EDITOR
        [ContextMenu("ManualInit")]
        public void ManualInit()
        {
            SetResourceEvent();
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
#endif
    }
}