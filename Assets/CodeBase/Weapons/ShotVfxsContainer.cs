using System.Collections;
using System.Collections.Generic;
using CodeBase.Services;
using CodeBase.Services.Pool;
using CodeBase.StaticData.ShotVfxs;
using UnityEngine;

namespace CodeBase.Weapons
{
    public class ShotVfxsContainer : MonoBehaviour
    {
        private readonly List<ShownVfx> _shown = new List<ShownVfx>();

        private IObjectsPoolService _objectsPoolService;
        private float _shotVfxLifetime;
        private Transform _root;
        private ShotVfxTypeId _shotVfxTypeId;
        private WaitForSeconds _coroutineLaunchShotVfx;

        public void Construct(float shotVfxLifetime, ShotVfxTypeId shotVfxTypeId, Transform root)
        {
            _shotVfxTypeId = shotVfxTypeId;
            _objectsPoolService = AllServices.Container.Single<IObjectsPoolService>();
            _root = root;

            if (_coroutineLaunchShotVfx == null || !Mathf.Approximately(_shotVfxLifetime, shotVfxLifetime))
                _coroutineLaunchShotVfx = new WaitForSeconds(shotVfxLifetime);

            _shotVfxLifetime = shotVfxLifetime;
        }

        public async void ShowShotVfx(Transform muzzleTransform)
        {
            // Remember the type at request time: Construct can change it while we wait for the pool,
            // and returning under the wrong key puts the VFX into another weapon's list.
            ShotVfxTypeId typeId = _shotVfxTypeId;
            GameObject shotVfx = await _objectsPoolService.GetShotVfx(typeId);

            if (shotVfx == null)
                return;

            if (this == null || !isActiveAndEnabled || muzzleTransform == null)
            {
                _objectsPoolService.ReturnShotVfx(typeId.ToString(), shotVfx);
                return;
            }

            shotVfx.transform.SetParent(_root);
            shotVfx.transform.position = muzzleTransform.position;
            shotVfx.transform.rotation = muzzleTransform.rotation;

            // Each shot keeps its own VFX. Before, one field was shared, so a second shot inside the
            // VFX lifetime overwrote it and the first VFX was never returned to the pool.
            var shown = new ShownVfx(shotVfx, typeId);
            _shown.Add(shown);
            StartCoroutine(CoroutineLaunchShotVfx(shown));
        }

        private IEnumerator CoroutineLaunchShotVfx(ShownVfx shown)
        {
            shown.GameObject.SetActive(true);
            yield return _coroutineLaunchShotVfx;
            Return(shown);
        }

        public void ReturnShotVfx()
        {
            StopAllCoroutines();

            for (int i = _shown.Count - 1; i >= 0; i--)
                Return(_shown[i]);
        }

        private void Return(ShownVfx shown)
        {
            _shown.Remove(shown);

            if (_objectsPoolService == null || shown.GameObject == null)
                return;

            _objectsPoolService.ReturnShotVfx(shown.TypeId.ToString(), shown.GameObject);
        }

        private readonly struct ShownVfx
        {
            public readonly GameObject GameObject;
            public readonly ShotVfxTypeId TypeId;

            public ShownVfx(GameObject gameObject, ShotVfxTypeId typeId)
            {
                GameObject = gameObject;
                TypeId = typeId;
            }
        }
    }
}
