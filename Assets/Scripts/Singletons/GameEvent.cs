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
        public Vec3EventChannelSo TouchGroundEvent;
        public Vec3EventChannelSo ClickGroundEvent0;
        public Vec3EventChannelSo ClickGroundEvent1;
        public CellHoldEventChannelSo TouchCellEvent;
        public CellHoldEventChannelSo ClickCellEvent0;
        public CellHoldEventChannelSo ClickCellEvent1;
        public StrEventChannelSo ShowTipEvent;
        public IntEventChannelSo GetFoodEvent;
        public VoidEventChannelSo ChooseCardEvent;
        public VoidEventChannelSo PlaceDoneEvent;
        public IntEventChannelSo ItemUnlockEvent;
        public VoidEventChannelSo DayStartEvent;
        public VoidEventChannelSo DayEndEvent;
        public VoidEventChannelSo OnPurchaseCardPack;

        public override void Init()
        {
        }
    }
}