using System.Collections;
using CodeBase.Data;
using CodeBase.Data.Progress;
using CodeBase.Data.Progress.Stats;
using CodeBase.Infrastructure.States;
using CodeBase.Logic;
using CodeBase.Services;
using CodeBase.Services.Ads;
using CodeBase.Services.Audio;
using CodeBase.Services.Input;
using CodeBase.Services.LeaderBoard;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.SaveLoad;
using CodeBase.Services.StaticData;
using CodeBase.UI.Elements.Hud;
using CodeBase.UI.Elements.Hud.MobileInputPanel;
using CodeBase.UI.Services.Windows;
using Plugins.SoundInstance.Core.Static;
using UnityEngine;

namespace CodeBase.UI.Windows.Common
{
    [RequireComponent(typeof(AudioSource))]
    public abstract class WindowBase : MonoBehaviour, IProgressReader
    {
        protected IWindowService _windowService;
        protected ISaveLoadService _saveLoadService;
        protected IPlayerProgressService _playerProgressService;
        protected IGameStateMachine _gameStateMachine;
        protected IStaticDataService _staticDataService;
        protected IAdsService _adsService;
        protected ILeaderboardService _leaderBoardService;
        protected IInputService _inputService;
        protected IAudioService _audioService;
        protected AudioSource _audioSource;
        protected GameObject _hero;
        protected float Volume;
        protected ProgressData ProgressData;
        private WindowId _windowId;
        protected LevelStats LevelStats;
        protected SceneId CurrentLevel;
        private OpenSettings _openSettings;
        private bool _isInitial;
        private MobileInput _mobileInput;
        protected PlayerInput PlayerInput;

        private void Awake() =>
            PlayerInput = new PlayerInput();

        public virtual void Construct(GameObject hero, WindowId windowId, OpenSettings openSettings,
            MobileInput mobileInput)
        {
            _inputService = AllServices.Container.Single<IInputService>();
            _windowService = AllServices.Container.Single<IWindowService>();
            _saveLoadService = AllServices.Container.Single<ISaveLoadService>();
            _gameStateMachine = AllServices.Container.Single<IGameStateMachine>();
            _staticDataService = AllServices.Container.Single<IStaticDataService>();
            _playerProgressService = AllServices.Container.Single<IPlayerProgressService>();
            _adsService = AllServices.Container.Single<IAdsService>();
            _leaderBoardService = AllServices.Container.Single<ILeaderboardService>();
            _audioService = AllServices.Container.Single<IAudioService>();
            _audioSource = GetComponent<AudioSource>();
            _hero = hero;
            _windowId = windowId;
            _openSettings = openSettings;
            _mobileInput = mobileInput;
            _isInitial = true;
        }

        protected void Close()
        {
            Hide();
            PlayCloseSound();

            if (!_windowService.IsAnotherActive(_windowId))
            {
                if (AllServices.Container.Single<IInputService>() is DesktopInputService)
                    Cursor.lockState = CursorLockMode.Locked;

                _hero.ResumeHero();
                Time.timeScale = Constants.TimeScaleResume;
                _openSettings.On();

                if (_mobileInput != null)
                    _mobileInput.On();
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);

            if (AllServices.Container.Single<IInputService>() is DesktopInputService)
                Cursor.lockState = CursorLockMode.Locked;

            _hero.ResumeHero();
            Time.timeScale = Constants.TimeScaleResume;
            _openSettings.On();

            if (_mobileInput != null)
                _mobileInput.On();
        }

        public void Show(bool showCursor = true)
        {
            gameObject.SetActive(true);
            _hero.StopHero();
            Time.timeScale = Constants.TimeScaleStop;

            if (AllServices.Container.Single<IInputService>() is DesktopInputService)
                ShowCursor(showCursor);

            _openSettings.Off();

            if (_mobileInput != null)
                _mobileInput.Off();

            if (!_isInitial)
                PlayOpenSound();
            else
                _isInitial = false;
        }

        private void ShowCursor(bool showCursor) =>
            Cursor.lockState = showCursor ? CursorLockMode.Confined : CursorLockMode.Locked;

        private void PlayCloseSound() =>
            _audioService.LaunchUIActionSound(UIActionSoundId.MenuClose, _hero.transform, _audioSource);

        private void PlayOpenSound() =>
            _audioService.LaunchUIActionSound(UIActionSoundId.MenuOpen, _hero.transform, _audioSource);

        public void LoadProgressData(ProgressData progressData)
        {
            ProgressData = progressData;
            LevelStats = ProgressData.AllStats.CurrentLevelStats;
        }

        protected void RestartLevel()
        {
            _windowService.ClearAll();
            ProgressData.AllStats.RestartedLevel();
            CountRestartInSavedProgress();
            SoundInstance.StopRandomMusic();
            AllServices.Container.Single<IGameStateMachine>()
                .Enter<LoadGameDataState, bool>(ProgressData.IsAsianMode);
        }

        // LoadGameDataState reloads the level-start progress from PlayerPrefs, which threw the restart
        // counter away. Count it in that saved snapshot; mid-level changes (money, ammo) are still discarded.
        private void CountRestartInSavedProgress()
        {
            ProgressData levelStart = _saveLoadService.LoadProgressData();

            if (levelStart == null)
                return;

            levelStart.AllStats.RestartedLevel();
            _saveLoadService.SaveProgressData(levelStart);
        }

        protected void InitializeAdsSDK()
        {
            if (_adsService.IsInitialized())
                AdsServiceInitializedSuccess();
            else
                StartCoroutine(_adsService.Initialize());
        }

        protected virtual void AdsServiceInitializedSuccess() =>
            _adsService.OnInitializeSuccess -= AdsServiceInitializedSuccess;

        protected void InitializeLeaderBoard()
        {
            if (_leaderBoardService.IsInitialized())
                RequestLeaderBoard();
            else
                StartCoroutine(CoroutineInitializeLeaderBoard());
        }

        protected virtual void RequestLeaderBoard() =>
            _leaderBoardService.OnInitializeSuccess -= RequestLeaderBoard;

        private IEnumerator CoroutineInitializeLeaderBoard()
        {
            yield return _leaderBoardService.Initialize();
        }

        protected void ShowSetValueError(string error)
        {
            GameLog.Info($"ShowSetValueError {error}");
            UnsubscribeSetValue();
        }

        protected void AddLevelResult()
        {
            // CurrentLevel is only set by ResultsWindow.AddData; the other windows left it at Initial,
            // which posted a single level's score to the whole-game leaderboard.
            SceneId level = CurrentLevel != SceneId.Initial ? CurrentLevel : LevelStats.SceneId;
            GameLog.Info($"AddLevelResult {level} {LevelStats.Score}");
            UnsubscribeSetValue();
            _leaderBoardService.OnSetValueError += ShowSetValueError;
            SubscribeSetValueSuccess();
            _leaderBoardService.SetValue(level.GetLeaderBoardName(ProgressData.IsAsianMode), LevelStats.Score);
        }

        protected void SuccessSetValue() =>
            UnsubscribeSetValue();

        protected virtual void SubscribeSetValueSuccess() =>
            _leaderBoardService.OnSetValueSuccess += SuccessSetValue;

        protected virtual void UnsubscribeSetValue()
        {
            _leaderBoardService.OnSetValueError -= ShowSetValueError;
            _leaderBoardService.OnSetValueSuccess -= SuccessSetValue;
        }
    }
}