using System;
using Unity.Properties;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.Items.Bindings
{
    [UxmlObject]
    public partial class ItemCountSpriteBinding : CustomBinding
    {
        protected override BindingResult Update(in BindingContext context)
        {
            ItemSO itemSO = context.dataSource as ItemSO;
            if (itemSO == null) return new BindingResult(BindingStatus.Failure, "DataSource is not an ItemSO!");

            VisualElement element = context.targetElement;

            if (ConverterGroups.TrySetValueGlobal(ref element, context.bindingId, itemSO.DisplaySprite, out VisitReturnCode errorCode))
            {
                return new BindingResult(BindingStatus.Success);
            }

            // Error handling
            string bindingTypename = TypeUtility.GetTypeDisplayName(typeof(ItemCountSpriteBinding));
            string bindingId = $"{TypeUtility.GetTypeDisplayName(element.GetType())}.{context.bindingId}";
            return errorCode switch
            {
                VisitReturnCode.InvalidPath => new BindingResult(BindingStatus.Failure, $"{bindingTypename}: Binding id `{bindingId}` is either invalid or contains a `null` value."),
                VisitReturnCode.InvalidCast => new BindingResult(BindingStatus.Failure, $"{bindingTypename}: Invalid conversion from `string` for binding id `{bindingId}`"),
                VisitReturnCode.AccessViolation => new BindingResult(BindingStatus.Failure, $"{bindingTypename}: Trying set value for binding id `{bindingId}`, but it is read-only."),
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
