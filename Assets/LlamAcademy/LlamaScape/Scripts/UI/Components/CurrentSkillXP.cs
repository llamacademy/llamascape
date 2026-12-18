using LlamAcademy.LlamaScape.Player.Skills;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    [UxmlElement]
    public partial class CurrentSkillXP : VisualElement
    {
        private VisualElement Icon;
        private VisualElement Label;
        
        public CurrentSkillXP()
        {
            VisualTreeAsset template = UIContentRootAsset.GetRootAsset()?.CurrentSkillXP.Load();
            template?.CloneTree(this);
            dataSourceType = typeof(SkillSO);

            Icon = this.Q("skill-icon");
            Label = this.Q<Label>("current-xp");
        }

        public void Bind(SkillSO skillSO)
        {
            dataSource = skillSO;
            Icon.dataSource = skillSO;
        }
    }
}