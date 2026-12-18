using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Ticker
{
    [DefaultExecutionOrder(-100)]
    public class GlobalGameTicker : MonoBehaviour
    {
        public float NextTickTime { get; private set; }
        public const float TICK_RATE = 0.6f;
        public static GlobalGameTicker Instance;

        [field: SerializeField] public int Tick { get; private set; }

        private Dictionary<int, HashSet<ITickable>> Tickables = new();
        private Dictionary<int, List<Action>> NextTickActions = new();

        private WaitForEndOfFrame WaitForEndOfFrame;

        /// <summary>
        /// Tickable will be added at the end of the frame so it is safe to register/unregister tickables within Tick()
        /// </summary>
        /// <param name="tickable"></param>
        public void RegisterTickable(ITickable tickable)
        {
            StartCoroutine(AddTickable(tickable));
        }

        /// <summary>
        /// Tickable will be removed at the end of the frame so it is safe to register/unregister tickables within Tick()
        /// </summary>
        /// <param name="tickable"></param>
        public void UnregisterTickable(ITickable tickable)
        {
            StartCoroutine(RemoveTickable(tickable));
        }

        /// <summary>
        /// Action will be added at the end of the frame so it is safe to register/unregister actions within Tick()
        /// </summary>
        /// <param name="action"></param>
        public void RegisterSingleTickAction(System.Action action)
        {
            StartCoroutine(AddAction(action));
        }

        /// <summary>
        /// Action will be added at the end of the frame so it is safe to register/unregister actions within Tick()
        /// </summary>
        /// <param name="action"></param>
        public void UnregisterSingleTickAction(System.Action action)
        {
            StartCoroutine(RemoveAction(action));
        }

        /// <summary>
        /// Action will be executed as a single tick action after <paramref name="ticks"/>.
        /// </summary>
        /// <param name="ticks"></param>
        /// <param name="action"></param>
        public void RegisterDelayedAction(int ticks, Action action)
        {
            StartCoroutine(DelayedAddAction(ticks, action));
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError(
                    "More than one GlobalGameTicker exists! Ensure it is only loaded one time! Destroying secondary instance.");
                Destroy(this);
                return;
            }

            Instance = this;
            WaitForEndOfFrame = new WaitForEndOfFrame();
        }

        private void Update()
        {
            if (Time.time < NextTickTime) return;

            int[] keys = Tickables.Keys.ToArray();
            Array.Sort(keys);
            foreach (int key in keys)
            {
                foreach (ITickable tickable in Tickables[key])
                {
                    tickable.Tick();
                }
            }

            keys = NextTickActions.Keys.ToArray();
            Array.Sort(keys);
            foreach (int key in keys)
            {
                foreach (Action action in NextTickActions[key])
                {
                    action?.Invoke();
                }
            }

            NextTickActions.Clear();

            NextTickTime = Time.time + TICK_RATE;
            Tick++;
        }

        private IEnumerator AddTickable(ITickable tickable)
        {
            yield return WaitForEndOfFrame;
            if (!Tickables.ContainsKey(tickable.Priority))
            {
                Tickables.Add(tickable.Priority, new HashSet<ITickable>(100));
            }

            Tickables[tickable.Priority].Add(tickable);
        }

        private IEnumerator RemoveTickable(ITickable tickable)
        {
            yield return WaitForEndOfFrame;
            if (!Tickables.ContainsKey(tickable.Priority))
            {
                yield break;
            }

            Tickables[tickable.Priority].Remove(tickable);
        }

        private IEnumerator AddAction(Action action, int priority = 0)
        {
            yield return WaitForEndOfFrame;
            if (!NextTickActions.ContainsKey(priority))
            {
                NextTickActions.Add(priority, new List<Action>(100));
            }

            NextTickActions[priority].Add(action);
        }

        private IEnumerator DelayedAddAction(int ticks, Action action)
        {
            int endTick = Tick + ticks;
            yield return new WaitUntil(() => Tick >= endTick);
            yield return AddAction(action);
        }

        private IEnumerator RemoveAction(Action action, int priority = 0)
        {
            yield return WaitForEndOfFrame;
            if (!NextTickActions.ContainsKey(priority))
            {
                yield break;
            }

            NextTickActions[priority].Remove(action);
        }
    }
}
