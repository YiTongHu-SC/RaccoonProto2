#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
#endif

using System.Collections;
using Core.Input;
using FMOD;
using I2.Loc;
using Matrix.Tools;
using Raccoon.Grid;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

#if !DISABLESTEAMWORKS
using Steamworks;
#endif

namespace Raccoon.Core
{
    public enum GameState
    {
        Init,
        Main,
        Loading,
        Play,
    }

    public enum GameTransition
    {
        Init,
        Start,
        ReturnMain,
        Complete
    }

    public class GameManager : MonoBehaviour
    {
        public GameObject SteamWorkGo;
        private InputManager InputManager { get; set; }
        public GameState CurrentState => StateMachine.CurrentStateID;
        private StateMachine<GameManager, GameState, GameTransition> StateMachine { get; set; }
        private SoundManager SoundManager { get; set; }
        public bool WorkPermitted { get; set; }
        private float ClickTimer { get; set; }
        public bool IsPaused { get; private set; }
        public bool IsOnEditMode { get; set; }
        public float LoadPlayProgress { get; private set; }
        private float LoadPlayTimer { get; set; }
        private bool IsLoadOver { get; set; }
        public bool IsStartNewGame { get; private set; }
        public float PlayDuration;

        public GraphicQualityManager GraphicQualityManager { get; private set; }

        private delegate void DoDelay();

        private void Awake()
        {
            SoundManager = GetComponentInChildren<SoundManager>();
            InputManager = GetComponent<InputManager>();
            StateMachine = new StateMachine<GameManager, GameState, GameTransition>(this);
            GraphicQualityManager = new GraphicQualityManager();
            GameEvent.Instance.Init();
        }

        private void Start()
        {
            GameData.Instance.GameManager = this;
            var initState = new InitState(GameState.Init);
            var mainState = new MainState(GameState.Main);
            var playState = new PlayState(GameState.Play);
            var loadingState = new LoadingState(GameState.Loading);
            initState.AddTransition(GameTransition.Init, GameState.Main);
            mainState.AddTransition(GameTransition.Start, GameState.Loading);
            loadingState.AddTransition(GameTransition.Complete, GameState.Play);
            playState.AddTransition(GameTransition.ReturnMain, GameState.Main);
            StateMachine.AddState(initState);
            StateMachine.AddState(mainState);
            StateMachine.AddState(loadingState);
            StateMachine.AddState(playState);
            StateMachine.SetCurrent(GameState.Init);
            ClickTimer = 0;
            WorkPermitted = true;
        }

        private void Update()
        {
            StateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (IsPaused) return;
            if (IsOnEditMode) return;
            switch (CurrentState)
            {
                case GameState.Play:
                    PlayDuration += Time.fixedDeltaTime;
                    GameData.Instance.FixedTick(Time.fixedDeltaTime);

                    ClickTimer += Time.fixedDeltaTime;
                    if (ClickTimer > GameConfig.Instance.ClickWorkInterval)
                    {
                        WorkPermitted = true;
                        ClickTimer = 0;
                    }

                    // 持续恢复体力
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
            IsPaused = pause;
        }

        private class InitState : FsmState<GameManager, GameState, GameTransition>
        {
            public InitState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context.SoundManager.gameObject.SetActive(true);
                Context.SoundManager.SetEnable(true);
                GameData.Instance.LoadDataMain();
                GameData.Instance.SoundManager = Context.SoundManager;
                GameData.Instance.InputManager = Context.InputManager;
                GameData.Instance.SaveManager.Init();
                Context.GameInit();
                Context.StateMachine.PerformTransition(GameTransition.Init);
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

        private void GameInit()
        {
            var firstLoadGame = GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.FirstLoadGame, true);
            if (!firstLoadGame)
            {
#if UNITY_EDITOR && UNITY_STANDALONE
                Debug.Log("First Load Game");

#if !DISABLESTEAMWORKS
                if (SteamManager.Initialized)
                {
                    Debug.Log($"check game lang: {SteamApps.GetCurrentGameLanguage()}");
                }
#endif

                // Save Game Settings
                Debug.Log("Set ResolutionOption Parameters");
#endif
                GameData.Instance.SaveManager.Save(RaccoonSaveData.FirstLoadGame, false);
                GameData.Instance.SaveManager.Save(RaccoonSaveData.FullScreen, true);
                GameData.Instance.SaveManager.Save(RaccoonSaveData.ResolutionOption, 0);
                GameData.Instance.SaveManager.Save(RaccoonSaveData.GraphicsQuality, 0);
                // Set Language
                string language = "English";

#if !DISABLESTEAMWORKS
                if (SteamManager.Initialized)
                {
                    switch (SteamApps.GetCurrentGameLanguage())
                    {
                        case "schinese":
                            language = "Chinese (Simplified)";
                            break;
                        case "tchinese":
                            language = "Chinese (Traditional)";
                            break;
                        case "english":
                            language = "English";
                            break;
                        case "japanese":
                            language = "Japanese";
                            break;
                        case "koreana":
                            language = "Korean";
                            break;
                        default:
                            language = "English";
                            break;
                    }
                }
#endif

                if (LocalizationManager.HasLanguage(language))
                {
                    LocalizationManager.CurrentLanguage = language;
                }
            }

            //从配置中修改画质选项
            var graphicQuality = GameData.Instance.SaveManager.Load<int>(RaccoonSaveData.GraphicsQuality, 0);
            GraphicQualityManager.SetQualityLevel((GraphicQuality)graphicQuality);

            SoundManager.LoadSound();
        }

        private class MainState : FsmState<GameManager, GameState, GameTransition>
        {
            public MainState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                // 主界面
                Context.LoadMainScene();
                GameEvent.Instance.OnEnterMainEvent.RaiseEvent();
                Context.SoundManager.PlayMain();
                GameData.Instance.SaveManager.EnterMain();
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

        private class PlayState : FsmState<GameManager, GameState, GameTransition>
        {
            public PlayState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameEvent.Instance.OnPlayStartEvent.RaiseEvent();
                GameData.Instance.LevelDirector.PlayStart();
                GameData.Instance.GameProcessManager.UnlockInitItems();
                GameData.Instance.SaveManager.EnterPlay();
                if (Context.IsStartNewGame)
                {
                    GameData.Instance.BuildingDataManager.InitGrid();
                }

                Context.SetPauseGame(false);
                Debug.Log("Enter Play");
            }

            public override void Exit()
            {
                GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenWidth, Screen.width);
                GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenHeight, Screen.height);
                Context.LoadMainScene();
            }

            public override void Reason(float deltaTime = 0)
            {
            }

            public override void Act(float deltaTime = 0)
            {
                if (Context.IsPaused) return;
                if (Context.IsOnEditMode) return;
                GameData.Instance.Tick(deltaTime);
            }
        }

        /// <summary>
        /// 切换场景
        /// 加载
        /// 游戏资源、地图、存档等
        /// </summary>
        private class LoadingState : FsmState<GameManager, GameState, GameTransition>
        {
            public LoadingState(GameState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                GameData.Instance.InitPlay();
                Context.LoadPlayProgress = 0;
                Context.LoadPlayTimer = 0;
                Context.IsLoadOver = false;
                Context.LoadPlayLevel();
                Debug.Log("Enter Loading");
                GameEvent.Instance.OnEnterLoadingEvent.RaiseEvent();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (Context.IsLoadOver)
                {
                    Context.StateMachine.PerformTransition(GameTransition.Complete);
                }
            }

            public override void Act(float deltaTime = 0)
            {
                Context.LoadPlayTimer += deltaTime;
                if (!(Context.LoadPlayTimer > GameConfig.Instance.GameLoadingMinTime)) return;
                if (Context.IsStartNewGame)
                {
                    Context.IsLoadOver = GameData.Instance.IsGridInitComplete;
                }
                else
                {
                    Context.IsLoadOver = GameData.Instance.SaveManager.IsLoadGameSucceed;
                }
            }
        }

        private void LoadMainScene()
        {
            SceneManager.LoadScene("Scenes/Main");
        }

        private void LoadPlayLevel()
        {
            if (!IsStartNewGame)
            {
                GameData.Instance.SaveManager.LoadGame();
            }

            StartCoroutine(LoadPlayCoroutine());
        }

        IEnumerator LoadPlayCoroutine()
        {
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("Scenes/Loading");
            yield return null;
            GameConfig.Instance.Init();
            yield return null;
            GameData.Instance.Init();
            yield return new WaitForSeconds(0.2f);
            var operation = SceneManager.LoadSceneAsync("Scenes/Play");
            if (operation != null)
            {
                operation.allowSceneActivation = false;
                while (!operation.isDone)
                {
                    LoadPlayProgress = Mathf.Min(LoadPlayTimer / GameConfig.Instance.GameLoadingMinTime,
                        operation.progress);
                    LoadPlayProgress = Mathf.Clamp01(LoadPlayProgress);
                    if (operation.progress >= 0.9f)
                    {
                        // 加载完毕
                        operation.allowSceneActivation = true;
                    }

                    yield return null;
                }

                if (IsStartNewGame)
                {
                    GameData.Instance.GameGrid.Init();
                }
            }
        }

        private IEnumerator DoDelayCoroutine(DoDelay doDelay, float delay)
        {
            yield return new WaitForSeconds(delay);
            doDelay.Invoke();
        }

        public void StartGame()
        {
            IsStartNewGame = true;
            SetPauseGame(false);
            GameData.Instance.SaveManager.StartNewSave();
            StateMachine.PerformTransition(GameTransition.Start);
        }

        public void ContinueGame()
        {
            IsStartNewGame = false;
            SetPauseGame(false);
            StateMachine.PerformTransition(GameTransition.Start);
        }

        public void ReturnMain()
        {
            GameData.Instance.SaveManager.SaveGame();
            StartCoroutine(ReturnMainCoroutine());
        }

        IEnumerator ReturnMainCoroutine()
        {
            while (!GameData.Instance.SaveManager.IsSaveGameSucceed)
            {
                yield return null;
            }

            StateMachine.PerformTransition(GameTransition.ReturnMain);
        }

        public void ExitGame()
        {
            GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenWidth, Screen.width);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenHeight, Screen.height);
            SoundManager.SaveSound();
            Destroy(SteamWorkGo);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}