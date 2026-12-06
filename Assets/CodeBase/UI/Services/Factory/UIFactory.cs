using System;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.Services.Registrator;
using CodeBase.UI.Elements.Hud.TutorialPanel;
using CodeBase.UI.Services.Windows;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CodeBase.UI.Services.Factory
{
    public class UIFactory : IUIFactory
    {
        private IAssets _assets;
        private IRegistratorService _registratorService;
        private Transform _uiRoot;
        private TutorialPanel _tutorialPanel;

        public UIFactory(IAssets assets, IRegistratorService registratorService)
        {
            _assets = assets;
            _registratorService = registratorService;
        }

        public async UniTask CreateUIRoot()
        {
            GameObject root = await _assets.Load<GameObject>(AssetAddresses.UIRoot);
            GameObject gameObject = Object.Instantiate(root);
            _uiRoot = gameObject.transform;
        }

        public Transform GetUIRoot() =>
            _uiRoot;

        public async UniTask<GameObject> CreateHud(GameObject hero)
        {
            var hudGameObject = await _registratorService.InstantiateRegisteredAsync(AssetAddresses.Hud);
            _tutorialPanel = hudGameObject.GetComponentInChildren<TutorialPanel>();

            return hudGameObject;
        }

        public UniTask<GameObject> CreateWindow(WindowId windowId) =>
            _registratorService.InstantiateRegisteredAsync(AddressOf(windowId), _uiRoot);

        private static string AddressOf(WindowId windowId) =>
            windowId switch
            {
                WindowId.Shop => AssetAddresses.ShopWindow,
                WindowId.Death => AssetAddresses.DeathWindow,
                WindowId.Settings => AssetAddresses.SettingsWindow,
                WindowId.Gifts => AssetAddresses.GiftsWindow,
                WindowId.Result => AssetAddresses.ResultWindow,
                WindowId.Authorization => AssetAddresses.AuthorizationWindow,
                WindowId.LeaderBoard => AssetAddresses.LeaderBoardWindow,
                WindowId.GameEnd => AssetAddresses.GameEndWindow,
                WindowId.StartNewGame => AssetAddresses.StartNewGameWindow,
                _ => throw new ArgumentOutOfRangeException(nameof(windowId), windowId, null)
            };

        public TutorialPanel GetTutorialPanel() =>
            _tutorialPanel;
    }
}