using EFT.InventoryLogic;

namespace Nalasmalssami.Util
{
    /// <summary>아이템(Item)의 태그 글자를 읽는다 — Item.GetItemComponent&lt;TagComponent&gt;().Name</summary>
    internal static class TagAccess
    {
        /// <summary>태그가 없거나 공백뿐이면 null.</summary>
        public static string GetTagName(Item item)
        {
            string name = item?.GetItemComponent<TagComponent>()?.Name;
            return string.IsNullOrWhiteSpace(name) ? null : name;
        }
    }
}
