using System;
using LlamAcademy.LlamaScape.Ticker;

namespace LlamAcademy.LlamaScape.Player.Skills
{
    public interface ISkillAction : ITickable
    {
        public string AnimationParameter { get; }
        public void Start();
        public void Cancel();
        public event Action<bool> OnCompletedOrCancelled;
        public event Action OnPerformed;
    }
}