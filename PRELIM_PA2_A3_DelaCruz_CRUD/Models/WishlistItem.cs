namespace WishlistApi.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public required string Gift { get; set; }
        public bool Like { get; set; }
    }
}