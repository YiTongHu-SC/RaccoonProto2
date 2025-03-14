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
        public VoidEventChannel CellUpdateEvent;
        public VoidEventChannel OnPlayStartEvent;
        public VoidEventChannel OnEnterLoadingEvent;
        public VoidEventChannel GameStartEnterEvent;
        public CellHoldEventChannel TouchCellEvent;
        public CellHoldEventChannel ClickCellEvent0;
        public CellHoldEventChannel ClickCellEvent1;
        public StrEventChannel ShowTipEvent;
        public IntLongEventChannel GetFoodEvent;
        public IntEventChannel ItemUnlockEvent;
        public VoidEventChannel ChooseCardEvent;
        public VoidEventChannel PlaceDoneEvent;
        public VoidEventChannel DayStartEvent;
        public VoidEventChannel NightStartEvent;
        public VoidEventChannel OnPurchaseCardPack;
        public VoidEventChannel OnPlayPlaceEvent;
        public SoundEffectEventChannelSo SoundEffectEvent;
        public VoidEventChannel OnStaminaRunOut;
        public VoidEventChannel OnStaminaFull;
        public CellHoldEventChannel OnPawnDespawn;
        public VoidEventChannel OnGameInit;
        public VoidEventChannel OnGameSaving;
        public VoidEventChannel OnEnterMainEvent;
        public VoidEventChannel RainStartEvent;
        public VoidEventChannel RainStopEvent;
        public VoidEventChannel ThunderEvent;
        public VoidEventChannel OnTaskOpenEvent;
        public IntEventChannel UpdateBuildingsEvent;
        public IntEventChannel UpdateUnLockItemsEvent;
        public IntEventChannel UpdateCollectAnimalsEvent;
        public VoidEventChannel UpdateTouchAnimalEvent;
        public VoidEventChannel UpdateAttackBirdEvent;
        public LongEventChannel UpdateCoinsEvent;
        public LongEventChannel UpdateProduceCoinsEvent;
        public VoidEventChannel ResetAchievementStatEvent;
        public VoidEventChannel OnClickAnimalEvent;
        public FloatEventChannelSo ZoomEvent { get; private set; }
        public VoidEventChannel MoveEventW;
        public VoidEventChannel MoveEventA;
        public VoidEventChannel MoveEventS;
        public VoidEventChannel MoveEventD;
        public override void Init()
        {
            MoveEventW = new VoidEventChannel();
            MoveEventA = new VoidEventChannel();
            MoveEventS = new VoidEventChannel();
            MoveEventD = new VoidEventChannel();
            ZoomEvent = new FloatEventChannelSo();
            CellUpdateEvent = new VoidEventChannel();
            OnPlayStartEvent = new VoidEventChannel();
            OnEnterLoadingEvent = new VoidEventChannel();
            GameStartEnterEvent = new VoidEventChannel();
            TouchCellEvent = new CellHoldEventChannel();
            ClickCellEvent0 = new CellHoldEventChannel();
            ClickCellEvent1 = new CellHoldEventChannel();
            ShowTipEvent = new StrEventChannel();
            GetFoodEvent = new IntLongEventChannel();
            ItemUnlockEvent = new IntEventChannel();
            ChooseCardEvent = new VoidEventChannel();
            PlaceDoneEvent = new VoidEventChannel();
            DayStartEvent = new VoidEventChannel();
            NightStartEvent = new VoidEventChannel();
            OnPurchaseCardPack = new VoidEventChannel();
            SoundEffectEvent = new SoundEffectEventChannelSo();
            OnPlayPlaceEvent = new VoidEventChannel();
            OnStaminaRunOut = new VoidEventChannel();
            OnStaminaFull = new VoidEventChannel();
            OnPawnDespawn = new CellHoldEventChannel();
            OnGameInit = new VoidEventChannel();
            OnGameSaving = new VoidEventChannel();
            OnEnterMainEvent = new VoidEventChannel();
            RainStartEvent = new VoidEventChannel();
            RainStopEvent = new VoidEventChannel();
            ThunderEvent = new VoidEventChannel();
            OnTaskOpenEvent = new VoidEventChannel();
            UpdateBuildingsEvent = new IntEventChannel();
            UpdateUnLockItemsEvent = new IntEventChannel();
            UpdateCollectAnimalsEvent = new IntEventChannel();
            UpdateTouchAnimalEvent = new VoidEventChannel();
            UpdateAttackBirdEvent = new VoidEventChannel();
            UpdateCoinsEvent = new LongEventChannel();
            UpdateProduceCoinsEvent = new LongEventChannel();
            ResetAchievementStatEvent = new VoidEventChannel();
            OnClickAnimalEvent = new VoidEventChannel();
        }
    }
}