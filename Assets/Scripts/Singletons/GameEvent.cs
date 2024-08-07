using Matrix;
using Matrix.Events;
using Matrix.Tools;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameEvent", menuName = "Singleton/GameEvent", order = 0)]
    public class GameEvent : SingletonScriptableObject<GameEvent>
    {
        public VoidEventChannelSo CellUpdateEvent;
        public VoidEventChannelSo GameSettleEvent;
        public VoidEventChannelSo GameContinueEvent;
        public VoidEventChannelSo GameStartEvent;
        // public Vec3EventChannelSo TouchGroundEvent;
        // public Vec3EventChannelSo ClickGroundEvent0;
        // public Vec3EventChannelSo ClickGroundEvent1;
        public CellHoldEventChannelSo TouchCellEvent;
        public CellHoldEventChannelSo ClickCellEvent0;
        public CellHoldEventChannelSo ClickCellEvent1;
        public StrEventChannelSo ShowTipEvent;
        public IntEventChannelSo GetFoodEvent;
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

        public override void Init()
        {
            // Load In Assets
            CellUpdateEvent = Resources.Load<VoidEventChannelSo>("EventChannels/CellUpdateEvent");
            GameSettleEvent = Resources.Load<VoidEventChannelSo>("EventChannels/GameSettleEvent");
            GameContinueEvent = Resources.Load<VoidEventChannelSo>("EventChannels/GameContinueEvent");
            GameStartEvent = Resources.Load<VoidEventChannelSo>("EventChannels/GameStartEvent");
            // TouchGroundEvent = Resources.Load<Vec3EventChannelSo>("EventChannels/TouchGroundEvent");
            // ClickGroundEvent0 = Resources.Load<Vec3EventChannelSo>("EventChannels/ClickGroundEvent0");
            // ClickGroundEvent1 = Resources.Load<Vec3EventChannelSo>("EventChannels/ClickGroundEvent1");
            TouchCellEvent = Resources.Load<CellHoldEventChannelSo>("EventChannels/TouchCellEvent");
            ClickCellEvent0 = Resources.Load<CellHoldEventChannelSo>("EventChannels/ClickCellEvent0");
            ClickCellEvent1 = Resources.Load<CellHoldEventChannelSo>("EventChannels/ClickCellEvent1");
            ShowTipEvent = Resources.Load<StrEventChannelSo>("EventChannels/ShowTipEvent");
            GetFoodEvent = Resources.Load<IntEventChannelSo>("EventChannels/GetFoodEvent");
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
        }
    }
}