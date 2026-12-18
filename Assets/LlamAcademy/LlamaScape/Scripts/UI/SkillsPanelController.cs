using System.Linq;
using System.Reflection;
using LlamAcademy.LlamaScape.Player.Skills;
using LlamAcademy.LlamaScape.UI.Panels;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    public class SkillsPanelController : AbstractPanelController
    {
        [SerializeField] private SkillsSO Skills;

        protected override void HandleUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            base.HandleUIReload(panelRenderer, rootElement, version);
            
            PropertyInfo[] properties = Skills.GetType().GetProperties().Where(property => property.PropertyType == typeof(SkillSO)).ToArray();
            foreach (PropertyInfo field in properties)
            {
                string expectedPropertyName = field.Name.ToLower();
                VisualElement template = Root.Q(expectedPropertyName);
                if (template == null)
                {
                    Debug.LogError("Skills Panel can't find a skill template for: " + expectedPropertyName);
                    continue;
                }

                VisualElement templateRoot = template.Q("skill-root");
                templateRoot.dataSource = field.GetValue(Skills);
            }

            Label totalLevel = Root.Q<Label>("total-level");
            totalLevel.dataSource = Skills;
        }
    }
}
