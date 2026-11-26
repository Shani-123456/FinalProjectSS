using System.Windows.Input;

namespace Myrestaurant.ViewModels.WelcomePages;

public class WelcomeViewModel : BaseViewModel
{
    public string TitleText { get; } = "myrestaurant";

    public string SubtitleText { get; } =
        "מצאו מסעדה שמתאימה בדיוק למה שחשוב לכם בארוחה הזו - איכות אוכל, מחיר משתלם, מהירות שירות או אווירה.";

    public ICommand StartCommand { get; }

    public WelcomeViewModel()
    {
        StartCommand = new Command(async () =>
        {
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync
                    ("myrestaurant",
                    "מסך הפתיחה מוכן. בהמשך נחבר לכאן את שאר המסכים.",
                    "אישור");
            }
        });
    }
}