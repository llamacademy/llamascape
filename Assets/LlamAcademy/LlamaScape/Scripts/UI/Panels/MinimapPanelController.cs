using LlamAcademy.LlamaScape.Player;
using LlamAcademy.LlamaScape.UI.Components;
using LlamAcademy.LlamaScape.UI.Events;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace LlamAcademy.LlamaScape.UI.Panels
{
    public class MinimapPanelController : AbstractPanelController
    {
        [SerializeField] private Camera Camera;
        [SerializeField] private PlayerContextSO PlayerContext;

        private const string ACTIVE_ORB_CLASS = "stat-orb--active";

        private CinemachineOrbitalFollow OrbitalFollow;
        private VisualElement Compass;
        private StatOrb RunEnergyOrb;
        private PathMover SubscribedPathMover;

        private RunEnergySO RunEnergy => PlayerContext.RunEnergy;

        protected override void Awake()
        {
            base.Awake();

            OrbitalFollow = Camera.GetComponent<CinemachineOrbitalFollow>();
        }

        protected override void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            base.HandleUIReload(panelRenderer, rootElement, version);
            Compass = Root.Q("compass");

            Compass.RegisterCallback<ClickEvent>(OnCompassClick);

            BindOrbs();
        }

        private void OnCompassClick(ClickEvent evt)
        {
            // Reset to point north / World Z forward
            OrbitalFollow.HorizontalAxis.Value = 0;
        }

        private void Update()
        {
            if (Compass != null)
            {
                Compass.style.rotate = new StyleRotate(new Rotate(-Camera.transform.rotation.eulerAngles.y));
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnsubscribeFromRunState();
        }

        private void BindOrbs()
        {
            StatOrb healthOrb = Root.Q<StatOrb>("health-container");
            healthOrb.Bind(PlayerContext.Hitpoints);

            RunEnergyOrb = Root.Q<StatOrb>("run-energy-container");
            RunEnergyOrb.Bind(RunEnergy);
            RunEnergyOrb.RegisterCallback<OrbClickEvent>(HandleClickRunEnergy);

            SubscribeToRunState();
        }

        /// <summary>
        /// Tracks the current PathMover's run state, releasing any previously tracked mover so repeated UI reloads
        /// never stack subscriptions.
        /// </summary>
        private void SubscribeToRunState()
        {
            UnsubscribeFromRunState();

            SubscribedPathMover = RunEnergy.PathMover;
            SubscribedPathMover.RunStateChanged += HandleRunStateChanged;
            HandleRunStateChanged(SubscribedPathMover.TilesPerTick == 2);
        }

        private void UnsubscribeFromRunState()
        {
            if (SubscribedPathMover == null) return;

            SubscribedPathMover.RunStateChanged -= HandleRunStateChanged;
            SubscribedPathMover = null;
        }

        private void HandleRunStateChanged(bool isRunning)
        {
            RunEnergyOrb.EnableInClassList(ACTIVE_ORB_CLASS, isRunning);
        }

        private void HandleClickRunEnergy(OrbClickEvent evt)
        {
            if (RunEnergy.PathMover.TilesPerTick == 2)
            {
                RunEnergy.PathMover.SetWalking();
            }
            else if (RunEnergy.PathMover.TilesPerTick == 1 && RunEnergy.Value > 0)
            {
                RunEnergy.PathMover.SetRunning();
            }
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void RegisterConverters()
        {
            ConverterGroup group = new("Orb Converters");

            Gradient gradient = new()
            {
                colorKeys = new[]
                {
                    new GradientColorKey(Color.red, 0.1f),
                    new GradientColorKey(Color.yellow, 0.4f),
                    new GradientColorKey(Color.yellow, 0.6f),
                    new GradientColorKey(Color.yellow, 0.6f),
                    new GradientColorKey(Color.green, 0.9f)
                }
            };

            group.AddConverter((ref int intValue) => new StyleColor(gradient.Evaluate(intValue / 100f)));
            group.AddConverter((ref int intValue) => new StyleLength(new Length(intValue, LengthUnit.Percent)));
            group.AddConverter((ref int intValue) => intValue.ToString("N0"));

            ConverterGroups.RegisterConverterGroup(group);
        }
    }
}
