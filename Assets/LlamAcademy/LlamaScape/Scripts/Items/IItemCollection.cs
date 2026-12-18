namespace LlamAcademy.LlamaScape.Items
{
    public interface IItemCollection
    {
        public bool HasRequiredItems(ItemTypeSO[] itemTypes);
        public ItemSO GetItemOfType(ItemTypeSO itemType);
    }
}
