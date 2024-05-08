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
        }

        private void Start()
        {
            // StateMachine
            var init = new InitState(GameState.Init);
            var start = new InitState(GameState.Start);
            var settle = new InitState(GameState.Settle);
            init.AddTransition(GameTransition.Start, GameState.Start);
            start.AddTransition(GameTransition.Pause, GameState.Settle);
            settle.AddTransition(GameTransition.Next, GameState.Start);
            StateMachine.AddState(init);
            StateMachine.AddState(start);
            StateMachine.AddState(settle);
            StateMachine.SetCurrent(GameState.Init);
            // Init
        }

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }

        private class InitState : FsmState<GameManager, GameState, GameTransition>
        {
            public InitState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameData.Instance.InputManager = Context.InputManager;
                var hero = GameData.Instance.SpawnHero(Context.HeroSocket.transform);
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

        private class StartState : FsmState<GameManager, GameState, GameTransition>
        {
            public StartState(GameState stateId) : base(stateId)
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
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private class SettleState : FsmState<GameManager, GameState, GameTransition>
        {
            public SettleState(GameState stateId) : base(stateId)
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
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }
    }
}