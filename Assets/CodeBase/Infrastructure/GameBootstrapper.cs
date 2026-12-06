using CodeBase.Data.Settings;
using CodeBase.Infrastructure.States;
using CodeBase.Services.Localization;
using CodeBase.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Infrastructure
{
    public class GameBootstrapper : MonoBehaviour, ICoroutineRunner
    {
        [SerializeField] private LoadingCurtain _curtainPrefab;
        [SerializeField] private AdListener _adListenerPrefab;
        [SerializeField] private AudioBackgroundChanger _audioBackgroundChangerPrefab;

        private Game _game;

        private void Awake()
        {
            DontDestroyOnLoad(this);
            Language language = GetLanguage();
            LoadingCurtain loadingCurtain = Instantiate(_curtainPrefab);
            SetLoadingText(language, loadingCurtain);
            Instantiate(_audioBackgroundChangerPrefab);
            _game = new Game(this, loadingCurtain, Instantiate(_adListenerPrefab), language);
            _game.StateMachine.Enter<BootstrapState>();
        }

        private void SetLoadingText(Language language, LoadingCurtain loadingCurtain)
        {
            loadingCurtain.GetComponentInChildren<Text>().text = LocalizationConstants.Loading.Get(language);
        }

        private Language GetLanguage()
        {
            SystemLanguage systemLanguage = Application.systemLanguage;

            switch (systemLanguage)
            {
                case SystemLanguage.Russian:
                    return Language.RU;
                case SystemLanguage.Turkish:
                    return Language.TR;
                default:
                    return Language.EN;
            }
        }
    }
}