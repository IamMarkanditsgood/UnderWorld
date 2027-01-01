using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Reusable projectiles of one character, grouped by prefab.</summary>
    public sealed class ProjectilePool : IDisposable
    {
        private readonly Dictionary<Projectile, ObjectPool<Projectile>> _pools =
            new Dictionary<Projectile, ObjectPool<Projectile>>();
        private bool _isDisposed;

        public Projectile Get(Projectile prefab)
        {
            if (_isDisposed) throw new ObjectDisposedException(nameof(ProjectilePool));

            if (!_pools.TryGetValue(prefab, out ObjectPool<Projectile> pool))
            {
                pool = CreatePool(prefab);
                _pools.Add(prefab, pool);
            }

            return pool.Get();
        }

        /// <summary>Destroys waiting projectiles. Those in flight finish and then destroy themselves.</summary>
        public void Dispose()
        {
            _isDisposed = true;
            foreach (ObjectPool<Projectile> pool in _pools.Values) pool.Dispose();
            _pools.Clear();
        }

        private ObjectPool<Projectile> CreatePool(Projectile prefab)
        {
            ObjectPool<Projectile> pool = null;
            pool = new ObjectPool<Projectile>(
                createFunc: () =>
                {
                    Projectile projectile = Object.Instantiate(prefab);
                    projectile.Completed = finished =>
                    {
                        if (_isDisposed) Object.Destroy(finished.gameObject);
                        else pool.Release(finished);
                    };
                    return projectile;
                },
                actionOnGet: projectile => projectile.gameObject.SetActive(true),
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile =>
                {
                    // The scene may have destroyed it first while unloading.
                    if (projectile != null) Object.Destroy(projectile.gameObject);
                });
            return pool;
        }
    }
}
