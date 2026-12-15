using System.Security.Cryptography;
using System.Text;
using Myrestaurant.Model;

namespace Myrestaurant.Services;

public class UserSessionService
{
    private readonly SQLiteDatabaseService _database;
    private bool _adminChecked;

    public UserSessionService(SQLiteDatabaseService database)
    {
        _database = database;
    }

    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    private async Task EnsureAdminExistsAsync()
    {
        if (_adminChecked)
            return;

        _adminChecked = true;
        if (await _database.GetUserByUsernameAsync("admin") == null)
        {
            string salt = CreateSalt();
            await _database.AddUserAsync(new User
            {
                Username = "admin",
                Salt = salt,
                PasswordHash = HashPassword("admin", salt),
                Role = "Admin"
            });
        }
    }

    public async Task<string?> RegisterAsync(string username, string password)
    {
        await EnsureAdminExistsAsync();
        username = username.Trim();

        if (await _database.GetUserByUsernameAsync(username) != null)
            return "שם המשתמש כבר תפוס, נסו שם אחר";

        string salt = CreateSalt();
        var user = new User
        {
            Username = username,
            Salt = salt,
            PasswordHash = HashPassword(password, salt),
            Role = "User"
        };

        await _database.AddUserAsync(user);
        return null;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        await EnsureAdminExistsAsync();
        var user = await _database.GetUserByUsernameAsync(username.Trim());
        if (user == null || HashPassword(password, user.Salt) != user.PasswordHash)
            return false;

        CurrentUser = user;
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    private static string CreateSalt() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    private static string HashPassword(string password, string salt)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
        return Convert.ToBase64String(bytes);
    }
}