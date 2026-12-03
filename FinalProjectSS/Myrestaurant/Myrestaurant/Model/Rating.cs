using SQLite;

namespace Myrestaurant.Model
{
    [Table("Ratings")]
    public class Rating
    {
        public const int MinScore = 1;
        public const int MaxScore = 10;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public int RestaurantId { get; set; }

        public int? UserId { get; set; }

        public int Food { get; set; }

        public int Service { get; set; }

        public int Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
