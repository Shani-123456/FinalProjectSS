using System.Windows.Input;
using Myrestaurant.Services;
using ViewModels;

namespace Myrestaurant.ViewModel.WelcomePages;

public class LoginViewModel : BaseViewModel
{
    private readonly SQLiteDatabaseService _db;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel(SQLiteDatabaseService db)
    {
        _db = db;
        LoginCommand = new Command(async () => await LoginAsync());
    }

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש להזין שם משתמש וסיסמה";
            return;
        }

        var user = await _db.GetUserByUsernameAsync(Username);
        if (user == null)
        {
            ErrorMessage = "שם משתמש או סיסמה שגויים";
            return;
        }

        Password = string.Empty;
        await Shell.Current.GoToAsync("//PreferencesPage");
    }
}