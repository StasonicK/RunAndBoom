using CodeBase.Services;
using CodeBase.UI.Elements.Hud.TutorialPanel;
using CodeBase.UI.Services.Windows;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CodeBase.UI.Services.Factory
{
    public interface IUIFactory : IService
    {
        UniTask CreateUIRoot();
        Transform GetUIRoot();
        UniTask<GameObject> CreateHud(GameObject hero);
        UniTask<GameObject> CreateWindow(WindowId windowId);
        TutorialPanel GetTutorialPanel();
    }
}