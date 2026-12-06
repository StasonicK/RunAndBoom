using System;
using CodeBase.Data;
using CodeBase.Data.Progress;
using CodeBase.Hero;
using CodeBase.Infrastructure.Factories;
using CodeBase.Logic;
using CodeBase.Logic.Level;
using CodeBase.Services.Ads;
using CodeBase.Services.Input;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.StaticData;
using CodeBase.StaticData;
using CodeBase.StaticData.Levels;
using CodeBase.UI.Elements.Hud;
using CodeBase.UI.Elements.Hud.MobileInputPanel;
using CodeBase.UI.Elements.Hud.MobileInputPanel.Joysticks;
using CodeBase.UI.Elements.Hud.WeaponsPanel;
using CodeBase.UI.Services.Factory;
using CodeBase.UI.Services.Windows;
using CodeBase.UI.Windows.Common;
using CodeBase.UI.Windows.StartNewGame;
using Cysharp.Threading.Tasks;
using Plugins.SoundInstance.Core.Static;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeBase.Infrastructure.States
{
    public class LoadSceneState : IPayloadedState<SceneId>
    {
        private const string LevelName = "Level_";
        private const string FinishPointTag = "FinishPoint";

        private static readonly WindowId[] LevelWindows =
        {
            WindowId.Shop, WindowId.Death, WindowId.Settings, WindowId.Gifts, WindowId.Result,
            WindowId.Authorization, WindowId.LeaderBoard, WindowId.GameEnd, WindowId.StartNewGame
        };

        private readonly IGameStateMachine _stateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly ILoadingCurtain _loadingCurtain;
        private readonly IGameFactory _gameFactory;
        private readonly IEnemyFactory _enemyFactory;
        private readonly IPlayerProgressService _progressService;
        private readonly IStaticDataService _staticDataService;
        private readonly IUIFactory _uiFactory;
        private readonly IWindowService _windowService;
        private readonly IInputService _inputService;
        private SceneId _sceneId;
        private bool _isInitial = true;
        private GameObject _hud;
        private IAdListener _adListener;
        private IAdsService _adsService;
        private GameObject _hero;
        private OpenSettings _openSettings;
        private MobileInput _mobileInput;

        public LoadSceneState(IGameStateMachine gameStateMachine, ISceneLoader sceneLoader,
            ILoadingCurtain loadingCurtain, IGameFactory gameFactory, IEnemyFactory enemyFactory,
            IPlayerProgressService progressService, IStaticDataService staticDataService, IUIFactory uiFactory,
            IWindowService windowService, IInputService inputService, IAdsService adsService, IAdListener adListener)
        {
            _stateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
            _loadingCurtain = loadingCurtain;
            _gameFactory = gameFactory;
            _enemyFactory = enemyFactory;
            _progressService = progressService;
            _staticDataService = staticDataService;
            _uiFactory = uiFactory;
            _windowService = windowService;
            _inputService = inputService;
            _adsService = adsService;
            _adListener = adListener;

            _loadingCurtain.FadedOut += TryPauseGame;
        }

        private void TryPauseGame()
        {
            if (_progressService.ProgressData.WorldData.ShowAdOnLevelStart)
            {
                if (Application.isEditor)
                    return;

                Time.timeScale = Constants.TimeScaleStop;
                SoundInstance.StopRandomMusic(false);
                _adsService.ShowInterstitialAd();
            }
        }

        public void Enter(SceneId payload)
        {
            _sceneId = payload;

            if (_sceneId.ToString().Contains(LevelName))
            {
                _loadingCurtain.Show();
                _gameFactory.CleanUp();
                _gameFactory.WarmUp();
            }

            _sceneLoader.Load(_sceneId, OnLoaded);
        }

        public void Exit()
        {
            _loadingCurtain.Hide();
        }

        private async void OnLoaded(SceneId sceneId)
        {
            await InitUIRoot();

            if (sceneId != SceneId.Initial)
                await InitializeGameWorld();

            InformProgressReaders();
            _stateMachine.Enter<GameLoopState>();
        }

        private void InformProgressReaders()
        {
            foreach (IProgressReader progressReader in _gameFactory.ProgressReaders)
                progressReader.LoadProgressData(_progressService.ProgressData);
        }

        private async UniTask InitializeGameWorld()
        {
            LevelStaticData levelData = LevelStaticData();

            if (levelData.InitializeHeroPosition)
            {
                _enemyFactory.CreateSpawnersRoot();
                await InitializeGameWorld(levelData);
                await InitializeSpawners(levelData);
            }
        }

        private async UniTask InitUIRoot() =>
            await _uiFactory.CreateUIRoot();

        private LevelStaticData LevelStaticData()
        {
            SceneId sceneId = Enum.Parse<SceneId>(SceneManager.GetActiveScene().name);
            return _staticDataService.ForLevel(sceneId);
        }

        private async UniTask InitializeGameWorld(LevelStaticData levelData)
        {
            _hero = await InitHero(levelData);
            await InitHud(_hero);
            await InitWindows(_hero);
            InitLevelTransfer(levelData);
            _adListener.Construct(_hero, _adsService, _progressService);
            _hero.StopHero();

            if (_sceneId == SceneId.Level_1 && _progressService.FirstLaunch)
                _windowService.Show<StartNewGameWindow>(WindowId.StartNewGame);
            else
                _windowService.HideAll();
        }

        private async UniTask InitializeSpawners(LevelStaticData levelData)
        {
            foreach (EnemySpawnerData spawnerData in levelData.EnemySpawners)
            {
                await _enemyFactory.CreateSpawner(spawnerData.Position.AsUnityVector(), spawnerData.EnemyTypeId);
            }
        }

        private async UniTask<GameObject> InitHero(LevelStaticData levelStaticData) =>
            await _gameFactory.CreateHero(levelStaticData.InitialHeroPosition);

        private void InitLevelTransfer(LevelStaticData levelData)
        {
            GameObject findWithTag = GameObject.FindWithTag(FinishPointTag);
            findWithTag.GetComponent<Finish>().Construct(levelData.Level, levelData.LevelTransfer.TransferTo);
        }

        private async UniTask InitHud(GameObject hero)
        {
            if (_hud == null)
                _hud = await _uiFactory.CreateHud(hero);

            _hud.GetComponentInChildren<HitRedFlashShower>().Construct(hero.GetComponent<HeroHealth>());

            HeroHealth heroHealth = hero.GetComponentInChildren<HeroHealth>();
            heroHealth.Construct(_staticDataService);

            if (_inputService is MobileInputService)
            {
                hero.GetComponent<HeroMovement>()
                    .ConstructMobilePlatform(_staticDataService, _hud.GetComponentInChildren<MoveJoystick>());
                hero.GetComponent<HeroRotating>()
                    .ConstructMobilePlatform(_hud.GetComponentInChildren<LookJoystick>(), _progressService);
            }
            else
            {
                hero.GetComponent<HeroMovement>()
                    .ConstructDesktopPlatform(_staticDataService, _inputService as DesktopInputService);
                hero.GetComponent<HeroRotating>().ConstructDesktopPlatform(_inputService, _progressService);
            }

            hero.GetComponent<HeroReloading>().Construct(_staticDataService);
            HeroReloading heroReloading = hero.GetComponent<HeroReloading>();
            HeroDeath heroDeath = hero.GetComponentInChildren<HeroDeath>();
            HeroWeaponSelection heroWeaponSelection = hero.GetComponentInChildren<HeroWeaponSelection>();
            heroWeaponSelection.Construct(heroDeath, heroReloading);
            _hud.GetComponentInChildren<Health>().Construct(heroHealth);
            _hud.GetComponentInChildren<WeaponsSelector>().Construct(heroWeaponSelection);
            _hud.GetComponentInChildren<ReloadingIndicator>().Construct(heroReloading, heroWeaponSelection);
            _hud.GetComponentInChildren<Crosshairs>().Construct(heroReloading, heroWeaponSelection);
        }

        private async UniTask InitWindows(GameObject hero)
        {
            if (_openSettings == null)
                _openSettings = _hud.GetComponent<OpenSettings>();

            if (_mobileInput == null)
                _mobileInput = _hud.GetComponentInChildren<MobileInput>();

            foreach (WindowId windowId in LevelWindows)
            {
                GameObject window = await _uiFactory.CreateWindow(windowId);

                if (window.TryGetComponent(out ItemsGeneratorBase generator))
                    generator.Construct(hero);

                window.GetComponent<WindowBase>().Construct(hero, windowId, _openSettings, _mobileInput);
                _windowService.AddWindow(windowId, window);
            }
        }
    }
}