using CodeBase.Services.PersistentProgress;
using Plugins.SoundInstance.Core.Static;
using UnityEngine;

namespace CodeBase.Services.Audio
{
    public class AudioService : IAudioService
    {
        private readonly IPlayerProgressService _progressService;

        public AudioService(IPlayerProgressService progressService) =>
            _progressService = progressService;

        public void LaunchBlastSound(BlastSoundId blastSoundId, Transform transform, AudioSource audioSource = null) =>
            PlayAt(blastSoundId switch
            {
                BlastSoundId.BlastGrenadeLauncher => AudioClipAddresses.BlastGrenadeLauncher,
                BlastSoundId.BlastRocketLauncherAndRpg => AudioClipAddresses.BlastRocketLauncherAndRpg,
                BlastSoundId.BlastMortar => AudioClipAddresses.BlastMortar,
                _ => null
            }, transform.position, audioSource);

        public void LaunchDestructionSound(DestructionSoundId destructionSoundId, Transform transform,
            AudioSource audioSource = null) =>
            PlayOn(destructionSoundId switch
            {
                DestructionSoundId.DestructionWoodenBox => AudioClipAddresses.DestructionWoodenBox,
                DestructionSoundId.DestructionConcrete => AudioClipAddresses.DestructionConcrete,
                _ => null
            }, transform, audioSource);

        public void LaunchDoorSound(DoorSoundId doorSoundId, Transform transform, AudioSource audioSource = null) =>
            PlayOn(doorSoundId switch
            {
                DoorSoundId.DoorOpening => AudioClipAddresses.DoorOpening,
                DoorSoundId.DoorClosing => AudioClipAddresses.DoorClosing,
                _ => null
            }, transform, audioSource);

        public void LaunchGameEventSound(GameEventSoundId gameEventSoundId, Transform transform,
            AudioSource audioSource = null) =>
            PlayOn(gameEventSoundId switch
            {
                GameEventSoundId.Death => AudioClipAddresses.Death,
                GameEventSoundId.GameWon => AudioClipAddresses.GameWon,
                GameEventSoundId.VictoryMusic => AudioClipAddresses.VictoryMusic,
                _ => null
            }, transform, audioSource);

        public void LaunchShopSound(ShopSoundId shopSoundId, Transform transform, AudioSource audioSource = null) =>
            PlayOn(shopSoundId switch
            {
                ShopSoundId.AmmoGotten => AudioClipAddresses.AmmoGotten,
                ShopSoundId.ItemGotten => AudioClipAddresses.ItemGotten,
                ShopSoundId.OneMoneyGotten => AudioClipAddresses.OneMoneyGotten,
                ShopSoundId.FewMoneyGotten => AudioClipAddresses.FewMoneyGotten,
                ShopSoundId.PouringMoneyGotten => AudioClipAddresses.PouringMoneyGotten,
                ShopSoundId.WeaponGotten => AudioClipAddresses.WeaponGotten,
                ShopSoundId.UpgradeLevel_1 => AudioClipAddresses.UpgradeLevel_1,
                ShopSoundId.UpgradeLevel_2 => AudioClipAddresses.UpgradeLevel_2,
                ShopSoundId.UpgradeLevel_3 => AudioClipAddresses.UpgradeLevel_3,
                ShopSoundId.NotEnoughMoney => AudioClipAddresses.NotEnoughMoney,
                ShopSoundId.FullRecovery => AudioClipAddresses.FullRecovery,
                _ => null
            }, transform, audioSource);

        public void LaunchShotSound(ShotSoundId shotSoundId, Transform transform, AudioSource audioSource = null)
        {
            // The shotgun sound stays where it was fired, the others follow the weapon.
            if (shotSoundId == ShotSoundId.ShotShotgun)
            {
                PlayAt(AudioClipAddresses.ShotShotgun, transform.position, audioSource);
                return;
            }

            PlayOn(shotSoundId switch
            {
                ShotSoundId.ShotPistol => AudioClipAddresses.ShotPistol,
                ShotSoundId.ShotSr => AudioClipAddresses.ShotSr,
                ShotSoundId.ShotSmg => AudioClipAddresses.ShotSmg,
                ShotSoundId.ShotMg => AudioClipAddresses.ShotMg,
                ShotSoundId.ShotGl => AudioClipAddresses.ShotGl,
                ShotSoundId.ShotRpg => AudioClipAddresses.ShotRpg,
                ShotSoundId.ShotRl => AudioClipAddresses.ShotRl,
                ShotSoundId.ShotMortar => AudioClipAddresses.ShotMortar,
                _ => null
            }, transform, audioSource);
        }

        public void LaunchUIActionSound(UIActionSoundId uiActionSoundId, Transform transform,
            AudioSource audioSource = null) =>
            PlayOn(uiActionSoundId switch
            {
                UIActionSoundId.ButtonDeny => AudioClipAddresses.ButtonDeny,
                UIActionSoundId.ButtonSuccess => AudioClipAddresses.ButtonSuccess,
                UIActionSoundId.CheckboxClick => AudioClipAddresses.CheckboxClick,
                UIActionSoundId.MenuClose => AudioClipAddresses.MenuClose,
                UIActionSoundId.MenuOpen => AudioClipAddresses.MenuOpen,
                UIActionSoundId.Generate => AudioClipAddresses.Generate,
                _ => null
            }, transform, audioSource);

        // The caller's AudioSource has always reached SoundInstance only as the is3D flag (sounds with a source
        // are 3D, the rest are flat), never as the settings template. Kept as is so the game sounds the same.
        private void PlayOn(string clipName, Transform transform, AudioSource audioSource)
        {
            if (clipName != null && _progressService.SettingsData.SoundOn)
                SoundInstance.InstantiateOnTransform(SoundInstance.GetClipFromLibrary(clipName), transform,
                    _progressService.SettingsData.SoundVolume, is3D: audioSource != null);
        }

        private void PlayAt(string clipName, Vector3 position, AudioSource audioSource)
        {
            if (clipName != null && _progressService.SettingsData.SoundOn)
                SoundInstance.InstantiateOnPos(SoundInstance.GetClipFromLibrary(clipName), position,
                    _progressService.SettingsData.SoundVolume, is3D: audioSource != null);
        }
    }
}
