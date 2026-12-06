using System.Collections.Generic;
using CodeBase.Enemy;
using CodeBase.Logic;
using UnityEngine;

namespace CodeBase.Projectiles.Hit
{
    public class DestroyWithBlast : MonoBehaviour
    {
        [SerializeField] private LayerMask _objectLayerMask;

        private const string DestructableTag = "Destructable";
        private const int MaxColliders = 32;

        // Shared by all blasts: they run one at a time on the main thread.
        private static readonly Collider[] Colliders = new Collider[MaxColliders];
        private static readonly HashSet<object> Hit = new HashSet<object>();

        public void HitAllAround(float sphereRadius, float damage)
        {
            Vector3 center = transform.position;
            PhysicsDebug.DrawDebug(center, sphereRadius, 10f);

            // An overlap query is what a zero-length sphere cast was used for, without allocating a new
            // hit array on every blast.
            int count = Physics.OverlapSphereNonAlloc(center, sphereRadius, Colliders, _objectLayerMask,
                QueryTriggerInteraction.Ignore);

            Hit.Clear();

            for (int i = 0; i < count; i++)
            {
                Collider collider = Colliders[i];
                Colliders[i] = null;

                // Same object a sphere cast hit reported: the rigidbody's, if the collider has one.
                Rigidbody body = collider.attachedRigidbody;
                GameObject target = body != null ? body.gameObject : collider.gameObject;

                if (target.CompareTag(DestructableTag))
                {
                    IDeath death = target.GetComponent<IDeath>();

                    if (death != null && Hit.Add(death))
                        death.Die();
                }
                else
                {
                    IHealth health = target.GetComponent<IHealth>();

                    // An enemy with several colliders used to take the blast damage once per collider.
                    if (health != null && Hit.Add(health))
                        health.TakeDamage(damage);
                }
            }

            Hit.Clear();
        }
    }
}