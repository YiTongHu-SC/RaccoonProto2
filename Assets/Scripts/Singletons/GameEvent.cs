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
        public VoidEventChannel CellUpdateEvent { get; private set; }
        public VoidEventChannel OnPlayStartEvent { get; private set; }
        public VoidEventChannel OnEnterLoadingEvent { get; private set; }
        public VoidEventChannel GameStartEnterEvent { get; private set; }
        public CellHoldEventChannel TouchCellEvent { get; private set; }
        public CellHoldEventChannel ClickCellEvent0 { get; private set; }
        public CellHoldEventChannel ClickCellEvent1 { get; private set; }
        public StrEventChannel ShowTipEvent { get; private set; }
        public IntLongEventChannel GetFoodEvent { get; private set; }
        public IntEventChannel ItemUnlockEvent { get; private set; }
        public VoidEventChannel ChooseCardEvent { get; private set; }
        public VoidEventChannel PlaceDoneEvent { get; private set; }
        public VoidEventChannel DayStartEvent { get; private set; }
        public VoidEventChannel NightStartEvent { get; private set; }
        public VoidEventChannel OnPurchaseCardPack { get; private set; }
        public VoidEventChannel OnPlayPlaceEvent { get; private set; }
        public SoundEffectEventChannelSo SoundEffectEvent { get; private set; }
        public VoidEventChannel OnStaminaRunOut { get; private set; }
        public VoidEventChannel OnStaminaFull { get; private set; }
        public CellHoldEventChannel OnPawnDespawn { get; private set; }
        public VoidEventChannel OnGameInit { get; private set; }
        public VoidEventChannel OnGameSaving { get; private set; }
        public VoidEventChannel OnEnterMainEvent { get; private set; }
        public VoidEventChannel RainStartEvent { get; private set; }
        public VoidEventChannel RainStopEvent { get; private set; }
        public VoidEventChannel ThunderEvent { get; private set; }
        public VoidEventChannel OnTaskOpenEvent { get; private set; }
        public IntEventChannel UpdateBuildingsEvent { get; private set; }
        public IntEventChannel UpdateUnLockItemsEvent { get; private set; }
        public IntEventChannel UpdateCollectAnimalsEvent { get; private set; }
        public VoidEventChannel UpdateTouchAnimalEvent { get; private set; }
        public VoidEventChannel UpdateAttackBirdEvent { get; private set; }
        public LongEventChannel UpdateCoinsEvent { get; private set; }
        public LongEventChannel UpdateProduceCoinsEvent { get; private set; }
        public VoidEventChannel ResetAchievementStatEvent { get; private set; }
        public VoidEventChannel OnClickAnimalEvent { get; private set; }
        public FloatEventChannelSo ZoomEvent { get; private set; }
        public VoidEventChannel CenteredEvent { get; private set; }

        public VoidEventChannel MoveEventW { get; private set; }
        public VoidEventChannel MoveEventA { get; private set; }
        public VoidEventChannel MoveEventS { get; private set; }
        public VoidEventChannel MoveEventD { get; private set; }
        public VoidEventChannel PressSecondaryEvent { get; private set; }
        public VoidEventChannel ReleaseSecondaryEvent { get; private set; }
        public VoidEventChannel EscEvent { get; private set; }
        public VoidEventChannel ToggleGameDebugEvent { get; private set; }
        public Vec2EventChannel StartMoveMapEvent { get; private set; }
        public VoidEventChannel EndMoveMapEvent { get; private set; }
        public Vec2EventChannel UpdateMoveMapEvent { get; private set; }

        public override void Init()
        {
            UpdateMoveMapEvent = new Vec2EventChannel();
            EndMoveMapEvent = new VoidEventChannel();
            StartMoveMapEvent = new Vec2EventChannel();
            ToggleGameDebugEvent = new VoidEventChannel();
            EscEvent = new VoidEventChannel();
            CenteredEvent = new VoidEventChannel();
            PressSecondaryEvent = new VoidEventChannel();
            ReleaseSecondaryEvent = new VoidEventChannel();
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