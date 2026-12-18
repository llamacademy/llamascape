using System;
using System.Collections.Generic;
using LlamAcademy.LlamaScape.DamageSystem;
using LlamAcademy.LlamaScape.EventBus;
using LlamAcademy.LlamaScape.Ticker;
using LlamAcademy.LlamaScape.UI.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class OverheadUIController : MonoBehaviour
    {
        [SerializeField] private Camera MainCamera;

        private const int MAX_HITSPLATS_TO_DISPLAY = 4;
        private const int HITSPLAT_TICK_DURATION = 3;
        private const int HEALTH_BAR_TICK_DURATION = 8;

        private static Vector2[] HITSPLAT_POSITIONS =
        {
            new(0, 0), // base, bottom
            new(0, 1), // top
            new(-0.707f, 0.707f), // left @ sqrt(2)/2
            new(0.707f, 0.707f), // right @ sqrt(2)/2
        };

        private Dictionary<IDamageable, OverheadDisplay> OverheadDisplays = new();
        private PanelRenderer PanelRenderer;
        private VisualElement Root;
        private VisualElement HealthBarLayer;
        private VisualElement HitsplatLayer;

        private void Awake()
        {
            PanelRenderer = GetComponent<PanelRenderer>();
        }

        protected void OnEnable()
        {
            PanelRenderer.RegisterUIReloadCallback(HandleUIReload);
        }

        protected virtual void OnDisable()
        {
            PanelRenderer.UnregisterUIReloadCallback(HandleUIReload);
            Bus<DamageEvent>.OnEvent -= HandleDamage;
        }

        private void Start()
        {
            Bus<DamageEvent>.OnEvent += HandleDamage;
        }

        private void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int _)
        {
            Root = rootElement;
            HealthBarLayer = Root.Q("health-bar-layer");
            HitsplatLayer = Root.Q("hitsplat-layer");
        }

        private void HandleDamage(DamageEvent evt)
        {
            if (HealthBarLayer == null || HitsplatLayer == null) return;

            OverheadDisplay overheadDisplay;
            if (!OverheadDisplays.TryGetValue(evt.Damageable, out overheadDisplay))
            {
                HealthBar healthBar = new();
                HealthBarLayer.Add(healthBar);
                overheadDisplay = new OverheadDisplay(healthBar);
                OverheadDisplays.Add(evt.Damageable, overheadDisplay);
            }

            overheadDisplay.LastHitTick = GlobalGameTicker.Instance.Tick;
            overheadDisplay.HealthBar.SetHealth(evt.Damageable.CurrentHealth, evt.Damageable.MaxHealth);

            List<HitsplatDisplay> existingHitsplats = overheadDisplay.Hitsplats;
            if (existingHitsplats.Count >= MAX_HITSPLATS_TO_DISPLAY)
            {
                return;
            }
            Hitsplat hitsplat = new();
            hitsplat.SetDamage(evt.Damage);
            HitsplatLayer.Add(hitsplat);

            existingHitsplats.Add(new HitsplatDisplay(
                hitsplat, 
                GetNextHitsplatDisplayLocation(existingHitsplats),
                GlobalGameTicker.Instance.Tick)
            );
        }

        private void LateUpdate()
        {
            if (MainCamera == null || Root == null) return;

            List<IDamageable> damageablesToRemove = new();

            foreach (KeyValuePair<IDamageable, OverheadDisplay> keyValuePair in OverheadDisplays)
            {
                IDamageable damageable = keyValuePair.Key;
                OverheadDisplay overheadDisplay = keyValuePair.Value;

                if (DamageableUtils.IsDestroyed(damageable) || !damageable.Transform.gameObject.activeInHierarchy)
                {
                    damageablesToRemove.Add(damageable);
                    continue;
                }

                RemoveExpiredHitsplats(overheadDisplay.Hitsplats);

                bool healthBarExpired =
                    overheadDisplay.LastHitTick + HEALTH_BAR_TICK_DURATION < GlobalGameTicker.Instance.Tick;
                if (healthBarExpired)
                {
                    damageablesToRemove.Add(damageable);
                    continue;
                }

                UpdateHealthBar(damageable, overheadDisplay.HealthBar);
                PositionHitsplats(damageable, overheadDisplay.Hitsplats);
            }

            foreach (IDamageable damageable in damageablesToRemove)
            {
                OverheadDisplays[damageable].RemoveFromHierarchy();
                OverheadDisplays.Remove(damageable);
            }
        }

        private void RemoveExpiredHitsplats(List<HitsplatDisplay> hitsplatDisplays)
        {
            HitsplatDisplay[] expiredHitsplats = hitsplatDisplays.FindAll((display) =>
                display.SpawnTick + HITSPLAT_TICK_DURATION < GlobalGameTicker.Instance.Tick).ToArray();
            foreach (HitsplatDisplay expiredHitsplat in expiredHitsplats)
            {
                expiredHitsplat.Hitsplat.RemoveFromHierarchy();
                hitsplatDisplays.Remove(expiredHitsplat);
            }
        }

        private void UpdateHealthBar(IDamageable damageable, HealthBar healthBar)
        {
            healthBar.SetHealth(damageable.CurrentHealth, damageable.MaxHealth);

            Vector2 overheadPositionOnScreen = RuntimePanelUtils.CameraTransformWorldToPanel(
                Root.panel,
                damageable.OverheadPosition, MainCamera
            );
            healthBar.style.translate =
                overheadPositionOnScreen
                - new Vector2(healthBar.resolvedStyle.width / 2, healthBar.resolvedStyle.height / 2);
            healthBar.MarkDirtyRepaint();
        }

        private void PositionHitsplats(IDamageable damageable, List<HitsplatDisplay> hitsplatDisplays)
        {
            Vector2 damageablePositionOnScreen = RuntimePanelUtils.CameraTransformWorldToPanel(
                Root.panel,
                damageable.Transform.position, MainCamera
            );
            foreach (HitsplatDisplay hitsplatDisplay in hitsplatDisplays)
            {
                hitsplatDisplay.Hitsplat.style.translate =
                    damageablePositionOnScreen +
                    hitsplatDisplay.RelativePosition * hitsplatDisplay.Hitsplat.resolvedStyle.height
                    - Vector2.one * (hitsplatDisplay.Hitsplat.resolvedStyle.height / 2);
                hitsplatDisplay.Hitsplat.MarkDirtyRepaint();
            }
        }

        private Vector2 GetNextHitsplatDisplayLocation(List<HitsplatDisplay> hitsplatDisplays)
        {
            bool[] positionIsFilled = new bool[4];

            foreach (HitsplatDisplay display in hitsplatDisplays)
            {
                for (int i = 0; i < HITSPLAT_POSITIONS.Length; i++)
                {
                    if (display.RelativePosition.Equals(HITSPLAT_POSITIONS[i]))
                    {
                        positionIsFilled[i] = true;
                        break;
                    }
                }
            }

            int firstIndex = Array.FindIndex(positionIsFilled, item => !item);
            return HITSPLAT_POSITIONS[firstIndex];
        }

        private class OverheadDisplay
        {
            public List<HitsplatDisplay> Hitsplats { get; } = new(MAX_HITSPLATS_TO_DISPLAY);
            public HealthBar HealthBar { get; }
            public int LastHitTick { get; set; }

            public OverheadDisplay(HealthBar healthBar)
            {
                HealthBar = healthBar;
            }

            public void RemoveFromHierarchy()
            {
                HealthBar.RemoveFromHierarchy();
                foreach (HitsplatDisplay hitsplatDisplay in Hitsplats)
                {
                    hitsplatDisplay.Hitsplat.RemoveFromHierarchy();
                }

                Hitsplats.Clear();
            }
        }

        private readonly struct HitsplatDisplay : IEquatable<HitsplatDisplay>
        {
            public Hitsplat Hitsplat { get; }
            public Vector2 RelativePosition { get; }
            public int SpawnTick { get; }

            public HitsplatDisplay(Hitsplat hitsplat, Vector2 relativePosition, int spawnTick)
            {
                Hitsplat = hitsplat;
                RelativePosition = relativePosition;
                SpawnTick = spawnTick;
            }

            public bool Equals(HitsplatDisplay other)
            {
                return Equals(Hitsplat, other.Hitsplat) && RelativePosition.Equals(other.RelativePosition) &&
                       SpawnTick == other.SpawnTick;
            }

            public override bool Equals(object obj)
            {
                return obj is HitsplatDisplay other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Hitsplat, RelativePosition, SpawnTick);
            }
        }
    }
}
