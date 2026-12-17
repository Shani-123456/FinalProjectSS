using SQLite;

namespace Myrestaurant.Model
{
    [Table("Ratings")]
    public class Rating
    {
        //דירוגים

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public int RestaurantId { get; set; }
        //? זה יכול להיות כם NULL
        public int? UserId { get; set; }

        public int Food { get; set; }

        public int Service { get; set; }

        public int Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
