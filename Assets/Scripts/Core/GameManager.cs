using Matrix.Tools;
using ParadoxNotion;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum GameState
    {
        Init,
        Start,
        Settle,
        Idle
    }

    public enum GameTransition
    {
        Start,
        Pause,
        Next
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Transform WorldSocket;
        private SpawnSocket HeroSocket { get; set; }
        private InputManager InputManager { get; set; }

        private StateMachine<GameManager, GameState, GameTransition> StateMachine { get; set; }
        private bool _workPermitted;
        private float _workTimer;
        public bool GamePaused { get; private set; }

        private void Awake()
        {
            GameEvent.Instance.Init();
            GameConfig.Instance.Init();
            GameData.Instance.Init();

            InputManager = GetComponent<InputManager>();
            HeroSocket = FindFirstObjectByType<SpawnSocket>();
            StateMachine = new StateMachine<GameManager, GameState, GameTransition>(this);
            GameData.Instance.GameManager = this;
        }

        private void Start()
        {
            // StateMachine
            var idle = new IdleState(GameState.Idle);
            var init = new InitState(GameState.Init);
            var start = new StartState(GameState.Start);
            var settle = new SettleState(GameState.Settle);
            idle.AddTransition(GameTransition.Start, GameState.Init);
            init.AddTransition(GameTransition.Start, GameState.Start);
            start.AddTransition(GameTransition.Pause, GameState.Settle);
            settle.AddTransition(GameTransition.Next, GameState.Start);
            StateMachine.AddState(idle);
            StateMachine.AddState(init);
            StateMachine.AddState(start);
            StateMachine.AddState(settle);
            StateMachine.SetCurrent(GameState.Idle);
            _workTimer = 0;
            _workPermitted = true;
        }

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (GamePaused) return;
            switch (StateMachine.CurrentStateID)
            {
                case GameState.Start:
                    GameData.Instance.FixedTick(Time.fixedDeltaTime);
                    break;
            }

            _workTimer += Time.fixedDeltaTime;
            if (_workTimer > GameConfig.Instance.ClickWorkInterval)
            {
                _workPermitted = true;
                _workTimer = 0;
            }
        }

        public void SetPauseGame(bool pause)
        {
            GamePaused = pause;
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameContinueEvent.EventRaised += Continue;
            GameEvent.Instance.ClickCellEvent0.EventRaised += PlayerWork;
        }


        private void Continue()
        {
            StateMachine.PerformTransition(GameTransition.Next);
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameContinueEvent.EventRaised -= Continue;
            GameEvent.Instance.ClickCellEvent0.EventRaised -= PlayerWork;
        }

        private class IdleState : FsmState<GameManager, GameState, GameTransition>
        {
            public IdleState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameData.Instance.InputManager = Context.InputManager;
                GameData.Instance.WorldSocket = Context.WorldSocket;
                // var hero = GameData.Instance.SpawnHeroAt(Context.HeroSocket.transform);
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (GameData.Instance.InitHexMapSuccess)
                {
                    Context.StateMachine.PerformTransition(GameTransition.Start);
                }
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private class InitState : FsmState<GameManager, GameState, GameTransition>
        {
            public InitState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                // 初始化游戏
                Context.InitGrid();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                Context.StateMachine.PerformTransition(GameTransition.Start);
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private void InitGrid()
        {
            foreach (var cell in GameData.Instance.BuildingDataManager.CellHolds.Keys)
            {
                var dist = HexMath.Distance(cell.Coord,
                    GameData.Instance.BuildingDataManager.OriginCell.Coord);
                if (dist <= GameConfig.Instance.InitCellRange)
                {
                    GameData.Instance.BuildingDataManager.CellHolds[cell].Cell.HexCellArea
                        .SetHexState(HexCellState.UnLocked);
                }
            }

            GameData.Instance.BuildingDataManager.RefreshCellState();
            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
        }

        private class StartState : FsmState<GameManager, GameState, GameTransition>
        {
            private float _timer;
            private float _timeThreshold;

            public StartState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                _timer = 0;
                _timeThreshold = GameConfig.Instance.DayDuration * 60;
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                _timer += deltaTime;
                // TODO: 切状态
                // if (_timer > _timeThreshold)
                // {
                //     Context.StateMachine.PerformTransition(GameTransition.Pause);
                // }
            }

            public override void Act(float deltaTime = 0)
            {
                if (Context.GamePaused) return;
                GameData.Instance.Tick(deltaTime);
            }
        }

        private class SettleState : FsmState<GameManager, GameState, GameTransition>
        {
            public SettleState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameEvent.Instance.GameSettleEvent.RaiseEvent();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private void PlayerWork(CellHold cellHold)
        {
            if (!_workPermitted) return;
            // 显示当前Hex
            if (cellHold.IsHolding)
            {
                switch (GameData.Instance.CurrentPlace)
                {
                    case ItemType.None:
                    case ItemType.Crop:
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                var crop = (Crop)cellHold.CurrentPlaceable;
                                if (crop.WorkState == WorkState.Idle)
                                {
                                    crop.DoWork(GameConfig.Instance.ClickWorkForce * RaccoonMath.IntRate);
                                }
                                else
                                {
                                    crop.Grow(GameConfig.Instance.ClickWorkForce * RaccoonMath.IntRate);
                                }

                                GameData.Instance.ClosePlaceable();
                                break;
                            case ItemType.Building:
                                if (cellHold.CurrentPlaceable.WorkState == WorkState.Idle)
                                {
                                    cellHold.CurrentPlaceable.DoWork(GameConfig.Instance.ClickWorkForce *
                                                                     RaccoonMath.IntRate);
                                }

                                break;
                        }

                        break;
                    default:
                        break;
                }
            }
        }
    }
}