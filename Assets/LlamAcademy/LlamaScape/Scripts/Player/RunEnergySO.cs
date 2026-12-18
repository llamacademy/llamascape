using LlamAcademy.LlamaScape.Items;
using LlamAcademy.LlamaScape.Player.Skills;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    [CreateAssetMenu(fileName = "Run Energy", menuName = "Player/Run Energy")]
    public class RunEnergySO : AbstractOrbStatSO
    {
        [SerializeField] private SkillSO AgilitySkill;
        [SerializeField] private WornEquipmentSO WornEquipmentSO;
        [SerializeField] private PlayerInventorySO InventorySO;

        [Header("Debug")]
        [SerializeField] private int RunUnits = 10_000;
        private const int MAX_RUN_UNITS = 10_000;

        public override int MaxValue => 100;

        public PathMover PathMover { get; private set; }

        public void UpdatePathMover(PathMover mover)
        {
            if (PathMover != null)
            {
                PathMover.OnMove -= HandleMove;
            }
            PathMover = mover;
            PathMover.OnMove += HandleMove;
        }

        public void ClearPathMover(PathMover mover)
        {
            if (PathMover == null || PathMover != mover) return;

            PathMover.OnMove -= HandleMove;
            PathMover = null;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            RunUnits = MAX_RUN_UNITS;
        }

        private void HandleMove(int tilesMoved)
        {
            if (tilesMoved == 2)
            {
                // TODO: incorporate weights from WornEquipment + Inventory.
                // TODO: Stamina Potions
                int weight = 0;
                // Formula from https://oldschool.runescape.wiki/w/Energy
                RunUnits = Mathf.Clamp(RunUnits - Mathf.FloorToInt(
                        60 + (67 * Mathf.Clamp(weight, 0, 64) / 64f)
                    ) * 1 - AgilitySkill.CurrentLevel / 300,
                    0, MAX_RUN_UNITS);
            }
        }

        protected override void DoTick()
        {
            // if it's walking, we aren't moving at all, or we are set to run but only took 1 step, regenerate.
            if (PathMover.TilesPerTick == 1 || !PathMover.IsMoving || PathMover.LastMoveAmount == 1)
            {
                // TODO: this may not reflect current game behavior after run energy updates
                // TODO: include graceful?
                RunUnits = Mathf.Clamp(RunUnits + Mathf.FloorToInt(AgilitySkill.CurrentLevel / 10f) + 15, 0, MAX_RUN_UNITS);
            }

            // Normalize value from 0-100
            SetValue(Mathf.FloorToInt((RunUnits / (float)MAX_RUN_UNITS) * 100));

            if (Value == 0)
            {
                PathMover.SetWalking();
            }
        }
    }
}
