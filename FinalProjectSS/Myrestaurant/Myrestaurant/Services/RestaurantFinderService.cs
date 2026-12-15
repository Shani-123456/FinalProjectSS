using Myrestaurant.Model;

namespace Myrestaurant.Services;

public class RestaurantFinderService
{
    public const int TopCount = 10;

    private readonly SQLiteDatabaseService _database;

    public RestaurantFinderService(SQLiteDatabaseService database)
    {
        _database = database;
    }

    public async Task<List<RestaurantResult>> GetTopRestaurantsAsync(SearchCriteria criteria)
    {
        var restaurants = await _database.GetRestaurantAveragesAsync(criteria.Location);

        double wFood = criteria.FoodImportance;
        double wService = criteria.ServiceImportance;
        double wPrice = criteria.PriceImportance;
        double totalWeight = wFood + wService + wPrice;

        foreach (var r in restaurants)
        {
            r.Score = totalWeight > 0
                ? (wFood * r.AvgFood + wService * r.AvgService + wPrice * r.AvgPrice) / totalWeight
                : 0;
        }

        var top = restaurants
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.RatingsCount)
            .Take(TopCount)
            .ToList();

        for (int i = 0; i < top.Count; i++)
            top[i].Rank = i + 1;

        return top;
    }
}