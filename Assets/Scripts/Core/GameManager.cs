using System;
using Matrix.Tools;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum GameState
    {
        Init,
        Start,
        Settle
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
            var init = new InitState(GameState.Init);
            var start = new StartState(GameState.Start);
            var settle = new SettleState(GameState.Settle);
            init.AddTransition(GameTransition.Start, GameState.Start);
            start.AddTransition(GameTransition.Pause, GameState.Settle);
            settle.AddTransition(GameTransition.Next, GameState.Start);
            StateMachine.AddState(init);
            StateMachine.AddState(start);
            StateMachine.AddState(settle);
            StateMachine.SetCurrent(GameState.Init);
        }

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            switch (StateMachine.CurrentStateID)
            {
                case GameState.Start:
                    GameData.Instance.FixedTick(Time.fixedDeltaTime);
                    break;
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameContinueEvent.EventRaised += Continue;
        }

        private void Continue()
        {
            StateMachine.PerformTransition(GameTransition.Next);
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameContinueEvent.EventRaised -= Continue;
        }

        private class InitState : FsmState<GameManager, GameState, GameTransition>
        {
            public InitState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameData.Instance.InputManager = Context.InputManager;
                GameData.Instance.WorldSocket = Context.WorldSocket;
                var hero = GameData.Instance.SpawnHero(Context.HeroSocket.transform);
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
    }
}