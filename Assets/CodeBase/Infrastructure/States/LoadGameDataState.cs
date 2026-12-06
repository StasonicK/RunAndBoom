using CodeBase.Data.Progress;
using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.SaveLoad;
using CodeBase.Services.StaticData;
using CodeBase.StaticData.Levels;

namespace CodeBase.Infrastructure.States
{
    public class LoadGameDataState : IPayloadedState<bool>
    {
        private const SceneId InitialLevel = SceneId.Level_1;

        private readonly IGameStateMachine _stateMachine;
        private readonly IPlayerProgressService _progressService;
        private readonly ISaveLoadService _saveLoadService;
        private readonly IStaticDataService _staticDataService;
        private readonly ILocalizationService _localizationService;
        private ProgressData _progressData;
        private SettingsData _settingsData;
        private Language _language;

        public LoadGameDataState(IGameStateMachine stateMachine, IPlayerProgressService progressService,
            ISaveLoadService saveLoadService, IStaticDataService staticDataService,
            ILocalizationService localizationService, Language language)
        {
            _staticDataService = staticDataService;
            _stateMachine = stateMachine;
            _progressService = progressService;
            _saveLoadService = saveLoadService;
            _localizationService = localizationService;
            _language = language;
        }

        public void Enter(bool payload)
        {
            LoadProgressOrInitNew(payload);
            _stateMachine.Enter<LoadSceneState, SceneId>(_progressService.ProgressData.AllStats.CurrentLevelStats
                .SceneId);
        }

        public void Exit()
        {
        }

        private void LoadProgressOrInitNew(bool isAsianMode)
        {
            _settingsData = _saveLoadService.LoadSettingsData();
            _progressData = _saveLoadService.LoadProgressData();

            if (_settingsData == null)
                CreateNewGameData(isAsianMode);
            else if (_progressData == null)
                // Settings can survive while progress is missing (e.g. a settings change saved after
                // "new game" cleared progress). Without this, ProgressData stays null and Enter throws.
                _progressData = CreateNewProgressData(isAsianMode);

            _settingsData.Validate();

            // New settings are created with the system language, so this covers both cases.
            _localizationService.ChangeLanguage(_settingsData.Language);

            _progressService.SetProgressData(_progressData);
            _progressService.SetSettingsData(_settingsData);
        }

        private void CreateNewGameData(bool isAsianMode)
        {
            _progressData = CreateNewProgressData(isAsianMode);
            _settingsData = new SettingsData(_language);
            _progressService.SetProgressData(_progressData);
            _progressService.SetSettingsData(_settingsData);
        }

        private ProgressData CreateNewProgressData(bool isAsianMode)
        {
            LevelStaticData levelStaticData = _staticDataService.ForLevel(InitialLevel);

            return isAsianMode
                ? new ProgressData(InitialLevel, levelStaticData.TargetPlayTime,
                    levelStaticData.MaxStarsScoreAsian, levelStaticData.EnemySpawners.Count, isAsianMode)
                : new ProgressData(InitialLevel, levelStaticData.TargetPlayTime,
                    levelStaticData.MaxStarsScoreStandard, levelStaticData.EnemySpawners.Count, isAsianMode);
        }
    }
}