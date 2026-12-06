using CodeBase.Services.Ads;
using CodeBase.Services.PersistentProgress;
using Plugins.SoundInstance.Core.Static;
using UnityEngine;

namespace CodeBase.Infrastructure
{
    public class AdListener : MonoBehaviour, IAdListener
    {
        private IAdsService _adsService;
        private GameObject _hero;
        private IPlayerProgressService _progressService;

        private void Awake() =>
            DontDestroyOnLoad(this);

        public void Construct(GameObject hero, IAdsService adsService, IPlayerProgressService progressService)
        {
            _hero = hero;
            _adsService = adsService;
            _progressService = progressService;

            ResumeGame();

            if (!Application.isEditor)
                InitializeAdsService();
        }

        private void InitializeAdsService()
        {
            GameLog.Info("InitializeAdsService");

            if (_adsService.IsInitialized())
            {
                SubscribeAdsEvents();
                ResumeGame();
            }
            else
            {
                _adsService.OnInitializeSuccess -= SubscribeAdsEvents;
                _adsService.OnInitializeSuccess += SubscribeAdsEvents;
                StartCoroutine(_adsService.Initialize());
            }
        }

        private void SubscribeAdsEvents()
        {
            GameLog.Info($"SubscribeAdsEvents");
            _adsService.OnInitializeSuccess -= SubscribeAdsEvents;
            _adsService.OnOfflineInterstitialAd -= OnOfflineAd;
            _adsService.OnClosedInterstitialAd -= AdClosed;
            _adsService.OnShowInterstitialAdError -= ShowError;
            _adsService.OnOfflineInterstitialAd += OnOfflineAd;
            _adsService.OnClosedInterstitialAd += AdClosed;
            _adsService.OnShowInterstitialAdError += ShowError;
        }

        private void OnOfflineAd()
        {
            GameLog.Info($"InterstitialAd OnOfflineAd");
            ResumeGame();
            _progressService.ProgressData.WorldData.ShowAdOnLevelStart = false;
        }

        private void AdClosed(bool isShowed)
        {
            GameLog.Info($"InterstitialAd AdClosed {isShowed}");
            ResumeGame();
            _progressService.ProgressData.WorldData.ShowAdOnLevelStart = false;
        }

        private void ShowError(string error)
        {
            GameLog.Info($"InterstitialAd ShowError {error}");
            ResumeGame();
            _progressService.ProgressData.WorldData.ShowAdOnLevelStart = false;
        }

        private void ResumeGame()
        {
            SoundInstance.StartRandomMusic();
            // Respect the music switch: before, music came back at full volume after an ad even when muted.
            float musicVolume = _progressService.SettingsData.MusicOn ? _progressService.SettingsData.MusicVolume : 0f;
            SoundInstance.musicVolume = musicVolume;
            SoundInstance.GetMusicSource().volume = musicVolume;
            Time.timeScale = Constants.TimeScaleResume;
        }
    }
}