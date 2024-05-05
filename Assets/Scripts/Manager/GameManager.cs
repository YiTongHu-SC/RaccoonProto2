using Core;
using Lean.Pool;
using Matrix.Tools;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Raccoon
{
    public enum GameState
    {
        Idle,
        Day,
        Night,
        Settlement
    }

    public enum GameTransition
    {
        StartGame,
        Next
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private RectTransform HealthBarSocket;
        [SerializeField] private Light2D GlobalLight;
        [SerializeField] private GameObject SettlementPanel;
        public GameState CurrentState;
        private SpawnSocket _spawnHeroSocket;
        public SpawnSocket[] SpawnSockets;
        private float DayTimer { get; set; }
        private float DayTotalDuration { get; set; }
        private float NightTime { get; set; }
        private LevelDirector LevelDirector { get; set; }
        private InputManager _inputManager;
        private StateMachine<GameManager, GameState, GameTransition> StateMachine { get; set; }
        private float _timer;
        private BlockUnit _currentBlock;

        private void Awake()
        {
            GameConfig.Instance.Init();
            GameData.Instance.Init();
            GameEvent.Instance.Init();
            GameData.Instance.HealthBarSocket = HealthBarSocket;
            SpawnSockets = FindObjectsByType<SpawnSocket>(FindObjectsSortMode.None);
            foreach (var socket in SpawnSockets)
            {
                if (socket.SpawnType == SpawnType.Hero)
                {
                    _spawnHeroSocket = socket;
                }
            }

            LevelDirector = GetComponent<LevelDirector>();
            _inputManager = GetComponent<InputManager>();
            GameData.Instance.RegisterInputManager(_inputManager);

            StateMachine = new StateMachine<GameManager, GameState, GameTransition>(this);
        }

        private void Start()
        {
            _currentBlock = GameData.Instance.BlockUnits[new Vector2Int(0, 0)];
            SettlementPanel.SetActive(false);
            DayTotalDuration = GameConfig.Instance.DayDuration * 60;
            NightTime = GameConfig.Instance.NightTime * 60;
            GameData.Instance.Camera = Camera.main;
            GameData.Instance.GameManager = this;
            GameData.Instance.SpawnHero(_spawnHeroSocket.transform);

            foreach (var socket in SpawnSockets)
            {
                switch (socket.SpawnType)
                {
                    case SpawnType.WorkAble:
                        GameData.Instance.SpawnWorkAble(socket.transform);
                        break;
                    case SpawnType.Loot:
                        GameData.Instance.SpawnLootObject(socket.transform);
                        break;
                }
            }

            var idleState = new IdleState(GameState.Idle);
            var dayState = new DayState(GameState.Day);
            var nightState = new NightState(GameState.Night);
            var settleState = new SettlementState(GameState.Settlement);
            idleState.AddTransition(GameTransition.StartGame, GameState.Day);
            dayState.AddTransition(GameTransition.Next, GameState.Night);
            nightState.AddTransition(GameTransition.Next, GameState.Settlement);
            settleState.AddTransition(GameTransition.Next, GameState.Idle);
            StateMachine.AddState(idleState);
            StateMachine.AddState(dayState);
            StateMachine.AddState(nightState);
            StateMachine.AddState(settleState);

            StateMachine.SetCurrent(GameState.Idle);
        }

        private void FixedUpdate()
        {
            StateMachine.Tick(Time.fixedDeltaTime);
            CurrentState = StateMachine.CurrentStateID;
        }

        private void Update()
        {
            GlobalLight.intensity = GameConfig.Instance.TimeToLight(GameData.Instance.TimeProgress);

            var pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var blockPos = new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
            _currentBlock.SetHighLight(false);
            if (GameData.Instance.BlockUnits.ContainsKey(blockPos))
            {
                _currentBlock = GameData.Instance.BlockUnits[blockPos];
                _currentBlock.SetHighLight(true);
            }
  
            if (_currentBlock.IsHighLight && Input.GetMouseButtonDown(0))
            {
                _currentBlock.SetBlock(GameData.Instance.CurrentBrush);
            }
        }

        public void SetGameNext()
        {
            StateMachine.PerformTransition(GameTransition.Next);
        }

        private class IdleState : FsmState<GameManager, GameState, GameTransition>
        {
            public IdleState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context.GlobalLight.intensity = 0;
                Context.LevelDirector.ResetDirector();
                Context.LevelDirector.Init();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                Context.StateMachine.PerformTransition(GameTransition.StartGame);
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private class DayState : FsmState<GameManager, GameState, GameTransition>
        {
            public DayState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context.DayTimer = 0;
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (Context.DayTimer > Context.NightTime)
                {
                    Context.StateMachine.PerformTransition(GameTransition.Next);
                }
            }

            public override void Act(float deltaTime = 0)
            {
                Context.DayTimer += deltaTime;
                GameData.Instance.CurrentTimeTick =
                    Mathf.FloorToInt(GameConfig.Instance.TotalTimeLen * Context.DayTimer / Context.DayTotalDuration);
                Context.LevelDirector.Tick();
            }
        }

        private class NightState : FsmState<GameManager, GameState, GameTransition>
        {
            public NightState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (Context.DayTimer > Context.DayTotalDuration)
                {
                    if (GameData.Instance.GetEnemyNum() == 0)
                    {
                        Context.StateMachine.PerformTransition(GameTransition.Next);
                    }
                }
            }

            public override void Act(float deltaTime = 0)
            {
                Context.DayTimer += deltaTime;
                GameData.Instance.CurrentTimeTick =
                    Mathf.FloorToInt(GameConfig.Instance.TotalTimeLen * Context.DayTimer / Context.DayTotalDuration);
                Context.LevelDirector.Tick();
            }
        }

        private class SettlementState : FsmState<GameManager, GameState, GameTransition>
        {
            public SettlementState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context.SettlementPanel.SetActive(true);
            }

            public override void Exit()
            {
                Context.SettlementPanel.SetActive(false);
            }

            public override void Reason(float deltaTime = 0)
            {
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }
    }
}