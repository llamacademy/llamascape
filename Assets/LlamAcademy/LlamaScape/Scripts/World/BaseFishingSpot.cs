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
    // TODO: maybe largely combine-able with Trees/ore?
    // TODO: reivist when actually implementing. Copy/pasted from BaseTree
    public class BaseFishingSpot : MonoBehaviour, IInteractable
    {
        [field: SerializeField] public bool IsDepleted { get; private set; }
        [field: SerializeField] public int InteractionRate { get; protected set; } = 4;
        [field: SerializeField] public int Priority { get; private set; } = IInteractable.DEFAULT_PRIORITY;
        [SerializeField] protected GameObject DepletedPrefab;
        [SerializeField] protected int RespawnTicks = 10;
        [SerializeField] protected float MoveChance = 0.5f;
        [SerializeField] protected float FishChance = 1;
        [SerializeField] protected ItemSO Fish;
        [SerializeField] protected InteractionVerbSO FishVerb;

        public Vector3 WorldPosition => transform.position;
        public Action OnMove;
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
                new($"Fish {UIUtils.Highlight(name)}", Interact, InteractionType.MoveAndExecute, ContextAction.DEFAULT_WALK_PRIORITY + 1, FishVerb),
                new($"Examine {UIUtils.Highlight(name)}", () => Debug.Log("I can see fish swimming in the water."), InteractionType.ImmediatelyExecute, ContextAction.DEFAULT_CANCEL_PRIORITY + 1)
            };
        }

        public virtual void Interact()
        {
            if (Random.value < FishChance)
            {
                // Is that safe? Or need instance? With instance we need some better equality check. Without instance, may modify them on accident.
                OnSuccessfulGather?.Invoke(Fish);
                Bus<PickupItemEvent>.Raise(new PickupItemEvent(Fish));
                if (Random.value < MoveChance)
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
                    OnMove?.Invoke();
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
