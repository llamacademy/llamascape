using LlamAcademy.LlamaScape.Player.Skills;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class SkillDisplay : VisualElement
    {
        private VisualElement SkillRoot;
        
        public SkillDisplay()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.SkillDisplay.Load();
            template?.CloneTree(this);

            SkillRoot = this.Q("skill-root");
        }

        public void Bind(SkillSO skillSO)
        {
            SkillRoot.dataSource = skillSO;
        }
    }
}