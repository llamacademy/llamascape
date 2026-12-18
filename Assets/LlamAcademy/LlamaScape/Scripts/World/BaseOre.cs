using System;
using System.Collections;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Events;
using LlamAcademy.LlamaScape.Ticker;
using LlamAcademy.LlamaScape.UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LlamAcademy.LlamaScape.World
{
    // TODO: maybe largely combine-able with Trees?
    // TODO: reivist when actually implementing. Copy/pasted from BaseTree
    public class BaseOre : MonoBehaviour, IInteractable
    {
        [field: SerializeField] public bool IsDepleted { get; private set; }
        [field: SerializeField] public int InteractionRate { get; protected set; } = 4;
        [field: SerializeField] public int Priority { get; private set; } = IInteractable.DEFAULT_PRIORITY;
        [SerializeField] protected GameObject DepletedPrefab;
        [SerializeField] protected int RespawnTicks = 10;
        [SerializeField] protected float DepleteChance = 0.5f;
        [SerializeField] protected float OreChance = 1;
        [SerializeField] protected ItemSO Ore;
        [SerializeField] protected InteractionVerbSO MineVerb;

        public Vector3 WorldPosition => transform.position;
        public Action OnDepleted;
        public Action<ItemSO> OnSuccessfulGather;

        protected ContextAction[] ContextActions;
        protected GameObject DepletedObject;

        protected virtual void Awake()
        {
            SetupContextActions();
        }

        protected virtual void SetupContextActions()
        {
            ContextActions = new ContextAction[]
            {
                new($"Mine {UIUtils.Highlight(name)}", Interact, InteractionType.MoveAndExecute, ContextAction.DEFAULT_WALK_PRIORITY + 1, MineVerb),
                new($"Examine {UIUtils.Highlight(name)}", () => Debug.Log("A rock."), InteractionType.ImmediatelyExecute, ContextAction.DEFAULT_CANCEL_PRIORITY + 1)
            };
        }

        public virtual void Interact()
        {
            if (Random.value < OreChance)
            {
                // Is that safe? Or need instance? With instance we need some better equality check. Without instance, may modify them on accident.
                OnSuccessfulGather?.Invoke(Ore);
                Bus<PickupItemEvent>.Raise(new PickupItemEvent(Ore));
                if (Random.value < DepleteChance)
                {
                    DepletedObject = Instantiate(DepletedPrefab, transform.position, transform.rotation,
                        new InstantiateParameters()
                        {
                            originalImmutable = true,
                            worldSpace = false
                        });

                    GlobalGameTicker.Instance.StartCoroutine(WaitForRespawn(GlobalGameTicker.Instance.Tick));
                    gameObject.SetActive(false);
                    IsDepleted = true;
                    OnDepleted?.Invoke();
                }
            }
        }

        protected virtual IEnumerator WaitForRespawn(int currentTick)
        {
            int respawnTick = currentTick + RespawnTicks;
            yield return new WaitUntil(() => GlobalGameTicker.Instance.Tick >= respawnTick);
            Destroy(DepletedObject);
            gameObject.SetActive(true);
            IsDepleted = false;
        }

        public virtual ContextAction[] GetContextActions() => ContextActions;
    }
}
