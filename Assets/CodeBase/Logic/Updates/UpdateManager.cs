using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Logic.Updates
{
    // One Update and one LateUpdate call for many small components instead of one native-to-managed
    // call per component. That per-call overhead is highest on WebGL, where every enemy used to run
    // 3-4 Update methods of its own.
    public sealed class UpdateManager : MonoBehaviour
    {
        private static UpdateManager _instance;
        private static bool _quitting;

        private readonly TickList<ITickable> _tickables = new TickList<ITickable>();
        private readonly TickList<ILateTickable> _lateTickables = new TickList<ILateTickable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
            _quitting = false;
        }

        public static void Register(ITickable tickable)
        {
            if (tickable != null && !_quitting)
                Instance()._tickables.Add(tickable);
        }

        public static void Unregister(ITickable tickable)
        {
            if (tickable != null && _instance != null)
                _instance._tickables.Remove(tickable);
        }

        public static void Register(ILateTickable tickable)
        {
            if (tickable != null && !_quitting)
                Instance()._lateTickables.Add(tickable);
        }

        public static void Unregister(ILateTickable tickable)
        {
            if (tickable != null && _instance != null)
                _instance._lateTickables.Remove(tickable);
        }

        private static UpdateManager Instance()
        {
            if (_instance != null)
                return _instance;

            var managerObject = new GameObject(nameof(UpdateManager));
            DontDestroyOnLoad(managerObject);
            _instance = managerObject.AddComponent<UpdateManager>();
            return _instance;
        }

        private void Update() =>
            _tickables.Run(Time.deltaTime, (tickable, deltaTime) => tickable.Tick(deltaTime));

        private void LateUpdate() =>
            _lateTickables.Run(Time.deltaTime, (tickable, deltaTime) => tickable.LateTick(deltaTime));

        private void OnApplicationQuit() =>
            _quitting = true;

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        private sealed class TickList<T> where T : class
        {
            private readonly List<T> _items = new List<T>(64);
            private readonly Dictionary<T, int> _indices = new Dictionary<T, int>(64);
            private bool _running;
            private bool _hasRemoved;

            public void Add(T item)
            {
                if (_indices.ContainsKey(item))
                    return;

                _indices.Add(item, _items.Count);
                _items.Add(item);
            }

            public void Remove(T item)
            {
                if (!_indices.TryGetValue(item, out int index))
                    return;

                _indices.Remove(item);

                // Removed while running (a component disabled by another one's tick): leave a hole
                // and compact after the loop, so no item is skipped or ticked twice.
                if (_running)
                {
                    _items[index] = null;
                    _hasRemoved = true;
                    return;
                }

                int last = _items.Count - 1;

                if (index != last)
                {
                    T moved = _items[last];
                    _items[index] = moved;
                    _indices[moved] = index;
                }

                _items.RemoveAt(last);
            }

            public void Run(float deltaTime, System.Action<T, float> tick)
            {
                // Items added during the loop start next frame.
                int count = _items.Count;
                _running = true;

                for (int i = 0; i < count; i++)
                {
                    T item = _items[i];

                    if (item == null)
                        continue;

                    // One failing component must not stop the others, as with separate Update methods.
                    try
                    {
                        tick(item, deltaTime);
                    }
                    catch (System.Exception exception)
                    {
                        Debug.LogException(exception, item as Object);
                    }
                }

                _running = false;

                if (_hasRemoved)
                    Compact();
            }

            private void Compact()
            {
                _hasRemoved = false;
                int write = 0;

                for (int read = 0; read < _items.Count; read++)
                {
                    T item = _items[read];

                    if (item == null)
                        continue;

                    _items[write] = item;
                    _indices[item] = write;
                    write++;
                }

                _items.RemoveRange(write, _items.Count - write);
            }
        }
    }
}
