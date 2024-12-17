using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class CharacterWorkOnDay : PlaceAbleComponent
    {
        private Tent _owner;

        public override void Init()
        {
            base.Init();
            _owner = (Tent)Owner;
        }

        public override void OnPlace()
        {
            base.OnPlace();
            _owner.Hero.IsDayActive = GameData.Instance.LevelDirector.IsOnDayTime;
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised += OnNightStart;
        }

        private void OnNightStart()
        {
            _owner.Hero.IsDayActive = false;
        }

        private void OnDayStart()
        {
            _owner.Hero.IsDayActive = true;
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised -= OnNightStart;
        }
    }
}