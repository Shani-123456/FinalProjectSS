using SQLite;

namespace Myrestaurant.Model
{
    /// One row in the "my ratings" history screen: a rating the logged-in user gave,
    /// together with the restaurant's name and location. Filled straight from a SQL JOIN.
    public class RatingHistoryItem
    {
        public int RatingId { get; set; }

        public string RestaurantName { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public int Food { get; set; }

        public int Service { get; set; }

        public int Price { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ScoresText => $"אוכל {Food} · שירות {Service} · מחיר {Price}";

        public string DateText => CreatedAt.ToString("dd/MM/yyyy HH:mm");
    }
}
