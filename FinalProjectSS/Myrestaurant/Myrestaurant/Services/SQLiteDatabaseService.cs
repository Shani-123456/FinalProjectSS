using Myrestaurant.Model;
using SQLite;

namespace Myrestaurant.Services;

public class SQLiteDatabaseService
{
    private const string DatabaseFileName = "myrestaurant.db3";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private SQLiteAsyncConnection? _connection;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection != null)
            return _connection;

        _connection = new SQLiteAsyncConnection(DatabasePath, Flags);
        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Restaurant>();
        await _connection.CreateTableAsync<Rating>();
        await SeedSampleDataAsync(_connection);

        return _connection;
    }

    // ---------------- Users ----------------

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        var db = await GetConnectionAsync();
        var users = await db.QueryAsync<User>(
            "SELECT * FROM Users WHERE lower(Username) = lower(?) LIMIT 1", username.Trim());
        return users.FirstOrDefault();
    }

    public async Task AddUserAsync(User user)
    {
        var db = await GetConnectionAsync();
        await db.InsertAsync(user);
    }

    // ---------------- Restaurants & Ratings ----------------

    public async Task<Restaurant> GetOrAddRestaurantAsync(string name, string location)
    {
        var db = await GetConnectionAsync();
        var existing = await db.QueryAsync<Restaurant>(
            "SELECT * FROM Restaurants WHERE lower(Name) = lower(?) AND lower(Location) = lower(?) LIMIT 1",
            name.Trim(), location.Trim());

        if (existing.Count > 0)
            return existing[0];

        var restaurant = new Restaurant { Name = name.Trim(), Location = location.Trim() };
        await db.InsertAsync(restaurant);
        return restaurant;
    }

    public async Task AddRatingAsync(Rating rating)
    {
        var db = await GetConnectionAsync();
        await db.InsertAsync(rating);
    }

    public async Task<List<RatingHistoryItem>> GetRatingsByUserAsync(int userId)
    {
        var db = await GetConnectionAsync();
        const string sql = @"
            SELECT t.Id         AS RatingId,
                   r.Name       AS RestaurantName,
                   r.Location   AS Location,
                   t.Food       AS Food,
                   t.Service    AS Service,
                   t.Price      AS Price,
                   t.CreatedAt  AS CreatedAt
            FROM Ratings t
            JOIN Restaurants r ON r.Id = t.RestaurantId
            WHERE t.UserId = ?
            ORDER BY t.CreatedAt DESC";

        return await db.QueryAsync<RatingHistoryItem>(sql, userId);
    }

    public async Task<bool> DeleteRatingAsync(int ratingId, int userId)
    {
        var db = await GetConnectionAsync();
        int rows = await db.ExecuteAsync(
            "DELETE FROM Ratings WHERE Id = ? AND UserId = ?", ratingId, userId);
        return rows > 0;
    }

    public async Task<List<RestaurantResult>> GetRestaurantAveragesAsync(string location)
    {
        var db = await GetConnectionAsync();
        const string sql = @"
            SELECT r.Id            AS Id,
                   r.Name          AS Name,
                   r.Location      AS Location,
                   AVG(t.Food)     AS AvgFood,
                   AVG(t.Service)  AS AvgService,
                   AVG(t.Price)    AS AvgPrice,
                   COUNT(t.Id)     AS RatingsCount
            FROM Restaurants r
            JOIN Ratings t ON t.RestaurantId = r.Id
            WHERE lower(r.Location) LIKE '%' || lower(?) || '%'
            GROUP BY r.Id, r.Name, r.Location";

        return await db.QueryAsync<RestaurantResult>(sql, location.Trim());
    }

    // ---------------- Sample Data ----------------

    private static async Task SeedSampleDataAsync(SQLiteAsyncConnection db)
    {
        if (await db.Table<Restaurant>().CountAsync() > 0)
            return;

        var r1 = new Restaurant { Name = "הגריל של יוסי", Location = "תל אביב" };
        var r2 = new Restaurant { Name = "ביסטרו הים", Location = "תל אביב" };
        var r3 = new Restaurant { Name = "המטבח של סבתא", Location = "ירושלים" };
        var r4 = new Restaurant { Name = "דגי המפרץ", Location = "חיפה" };
        var r5 = new Restaurant { Name = "Trattoria Sole", Location = "רומא" };
        var r6 = new Restaurant { Name = "Le Petit Coin", Location = "פריז" };

        await db.InsertAsync(r1);
        await db.InsertAsync(r2);
        await db.InsertAsync(r3);
        await db.InsertAsync(r4);
        await db.InsertAsync(r5);
        await db.InsertAsync(r6);

        await db.InsertAllAsync(new[]
        {
            new Rating { RestaurantId = r1.Id, Food = 9, Service = 7, Price = 5 },
            new Rating { RestaurantId = r2.Id, Food = 8, Service = 9, Price = 4 },
            new Rating { RestaurantId = r3.Id, Food = 10, Service = 8, Price = 7 },
            new Rating { RestaurantId = r4.Id, Food = 9, Service = 7, Price = 6 },
            new Rating { RestaurantId = r5.Id, Food = 10, Service = 7, Price = 6 },
            new Rating { RestaurantId = r6.Id, Food = 9, Service = 9, Price = 3 }
        });
    }
}