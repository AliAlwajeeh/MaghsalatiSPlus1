// في: Models/Category.cs
namespace MaghsalatiSPlus.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // لربط القسم بصاحب المغسلة الذي أنشأه
        public string ShopOwnerId { get; set; }
        public virtual ShopOwner ShopOwner { get; set; }
    }
}