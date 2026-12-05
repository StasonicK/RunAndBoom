using CodeBase.Data;
using CodeBase.Data.Progress;
using CodeBase.Data.Settings;
using CodeBase.Infrastructure.Factories;
using CodeBase.Services.PersistentProgress;
using UnityEngine;

namespace CodeBase.Services.SaveLoad
{
    public class SaveLoadService : ISaveLoadService
    {
        private readonly IPlayerProgressService _progressService;
        private readonly IGameFactory _gameFactory;

        // private const string GameDataKey = "GameData";
        private const string ProgressDataKey = "ProgressData";
        private const string SettingsDataKey = "SettingsData";

        public SaveLoadService(IGameFactory gameFactory)
        {
            _progressService = AllServices.Container.Single<IPlayerProgressService>();
            _gameFactory = gameFactory;
        }

        // On WebGL PlayerPrefs reach IndexedDB only on Save() or a clean quit, and closing the tab
        // isn't one, so every write is followed by PlayerPrefs.Save().
        public void SaveProgressData()
        {
            foreach (IProgressSaver progressWriter in _gameFactory.ProgressWriters)
                progressWriter.UpdateProgressData(_progressService.ProgressData);

            PlayerPrefs.SetString(ProgressDataKey, _progressService.ProgressData.ToJson());
            PlayerPrefs.Save();
            // PlayerPrefs.SetString(ProgressDataKey, _progressService.GameData.ProgressData.ToJson());
        }

        public void SaveSettingsData()
        {
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveProgressData(ProgressData progressData)
        {
            PlayerPrefs.SetString(ProgressDataKey, progressData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveMusicOn(bool musicOn)
        {
            _progressService.SettingsData.SetMusicSwitch(musicOn);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveSoundOn(bool soundOn)
        {
            _progressService.SettingsData.SetSoundSwitch(soundOn);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveMusicVolume(float value)
        {
            _progressService.SettingsData.SetMusicVolume(value);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveSoundVolume(float value)
        {
            _progressService.SettingsData.SetSoundVolume(value);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveLanguage(Language language)
        {
            _progressService.SettingsData.SetLanguage(language);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void SaveAimValue(float value)
        {
            _progressService.SettingsData.SetAimSensitiveMultiplier(value);
            PlayerPrefs.SetString(SettingsDataKey, _progressService.SettingsData.ToJson());
            PlayerPrefs.Save();
        }

        public void ClearProgressData()
        {
            _progressService.ClearProgressData();
            // Only the progress: DeleteAll also wiped the player's settings (volume, language, sensitivity).
            PlayerPrefs.DeleteKey(ProgressDataKey);
            PlayerPrefs.Save();
        }

        public ProgressData LoadProgressData()
        {
            string s = PlayerPrefs.GetString(ProgressDataKey);
            return s?.ToDeserialized<ProgressData>();
        }

        public SettingsData LoadSettingsData()
        {
            string s = PlayerPrefs.GetString(SettingsDataKey);
            return s?.ToDeserialized<SettingsData>();
        }

        // public void SaveGameData()
        // {
        //     foreach (IProgressSaver progressWriter in _gameFactory.ProgressWriters)
        //         progressWriter.UpdateProgress(_progressService.ProgressData);
        //
        //     PlayerPrefs.SetString(GameDataKey, _progressService.GameData.ToJson());
        // }

        // public void ClearGameData()
        // {
        //     _progressService.ClearGameData();
        //     PlayerPrefs.DeleteAll();
        // }

        // public GameData LoadGameData()
        // {
        //     string s = PlayerPrefs.GetString(GameDataKey);
        //     return s?.ToDeserialized<GameData>();
        // }
    }
}