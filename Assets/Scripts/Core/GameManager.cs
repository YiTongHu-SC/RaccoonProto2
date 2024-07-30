using System.Collections;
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
        Settle,
        Next
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Transform WorldSocket;
        private SpawnSocket HeroSocket { get; set; }
        private InputManager InputManager { get; set; }
        public GameState CurrentState => StateMachine.CurrentStateID;
        private StateMachine<GameManager, GameState, GameTransition> StateMachine { get; set; }
        private bool WorkPermitted { get; set; }
        private float ClickTimer { get; set; }
        private bool GamePaused { get; set; }
        private float DayTimer { get; set; }
        private float MaxDayTime { get; set; }
        public float TimeProgress => Mathf.Clamp01(DayTimer / MaxDayTime);
        public int Date = 0;
        public float StartDayDelay = 1f;

        public delegate void DoDelay();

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
            start.AddTransition(GameTransition.Settle, GameState.Settle);
            settle.AddTransition(GameTransition.Next, GameState.Start);
            StateMachine.AddState(idle);
            StateMachine.AddState(init);
            StateMachine.AddState(start);
            StateMachine.AddState(settle);
            StateMachine.SetCurrent(GameState.Idle);
            ClickTimer = 0;
            WorkPermitted = true;
            DayTimer = 0;
            MaxDayTime = GameConfig.Instance.DayDuration * 60;
            Date = 0;
        }

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (GamePaused) return;
            switch (CurrentState)
            {
                case GameState.Start:
                    GameData.Instance.FixedTick(Time.fixedDeltaTime);

                    ClickTimer += Time.fixedDeltaTime;
                    if (ClickTimer > GameConfig.Instance.ClickWorkInterval)
                    {
                        WorkPermitted = true;
                        ClickTimer = 0;
                    }

                    DayTimer += Time.fixedDeltaTime;
                    if (DayTimer > MaxDayTime)
                    {
                        StateMachine.PerformTransition(GameTransition.Settle);
                    }

                    RecoverStamina(
                        (int)(GameConfig.Instance.StaminaRecovery * RaccoonMath.IntRate * Time.fixedDeltaTime));
                    break;
            }
        }

        private void RecoverStamina(int val)
        {
            GameData.Instance.AddStamina(val);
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
            GameEvent.Instance.DayEndEvent.RaiseEvent();
            StartCoroutine(DoDelayCoroutine(
                () => StateMachine.PerformTransition(GameTransition.Next), StartDayDelay));
            StartCoroutine(DoDelayCoroutine(
                () => GameData.Instance.CameraController.SetVignette(0), 0.5f * StartDayDelay));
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
            public StartState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context.DayTimer = 0;
                Context.Date++;
                GameData.Instance.AddStamina(GameConfig.Instance.MaxStamina * RaccoonMath.IntRate);
                if (Context.Date > 1)
                {
                    GameEvent.Instance.DayStartEvent.RaiseEvent();
                }
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
            }

            public override void Act(float deltaTime = 0)
            {
                if (Context.GamePaused) return;
                GameData.Instance.Tick(deltaTime);
                var intensity = GameConfig.Instance.TimeToVignette(Context.TimeProgress);
                GameData.Instance.CameraController.SetVignette(intensity);
            }
        }

        private class SettleState : FsmState<GameManager, GameState, GameTransition>
        {
            private bool IsTriggered { get; set; }

            public SettleState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                IsTriggered = false;
                GameEvent.Instance.GameSettleEvent.RaiseEvent();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (!IsTriggered)
                {
                    IsTriggered = true;
                    Context.Continue();
                }
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private void PlayerWork(CellHold cellHold)
        {
            if (!WorkPermitted) return;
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
                                if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                     RaccoonMath.IntRate))
                                {
                                    Debug.Log("ClickWork");
                                    WorkPermitted = false;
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
                                }
                                else
                                {
                                    GameEvent.Instance.ShowTipEvent.RaiseEvent("体力不足");
                                }

                                break;
                            case ItemType.Building:
                                // 禁止点击建筑工作
                                // WorkPermitted = false;
                                // if (cellHold.CurrentPlaceable.WorkState == WorkState.Idle)
                                // {
                                //     cellHold.CurrentPlaceable.DoWork(GameConfig.Instance.ClickWorkForce *
                                //                                      RaccoonMath.IntRate);
                                // }

                                break;
                        }

                        break;
                    default:
                        break;
                }
            }
        }

        private IEnumerator DoDelayCoroutine(DoDelay doDelay, float delay)
        {
            yield return new WaitForSeconds(delay);
            doDelay.Invoke();
        }
    }
}