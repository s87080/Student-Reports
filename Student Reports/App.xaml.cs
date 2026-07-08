//using Microsoft.Extensions.DependencyInjection;

//namespace Student_Reports
//{
//    public partial class App : Application
//    {
//        public App()
//        {
//            InitializeComponent();
//        }

//        protected override Window CreateWindow(IActivationState? activationState)
//        {
//            return new Window(new AppShell());
//        }
//    }
//}
using Student_Reports.AppPages;

namespace Student_Reports;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        ApplyTheme();

        RequestedThemeChanged += App_RequestedThemeChanged;
    }

    private void App_RequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        if (Current!.RequestedTheme == AppTheme.Dark)
        {
            Current.Resources["BackgroundColor"] = Color.FromArgb("#121212");
            Current.Resources["TextPrimaryColor"] = Colors.White;
            Current.Resources["Black"] = Colors.White;
            Current.Resources["BorderColor"] = Color.FromArgb("#1E1E1E");
            Current.Resources["Gray400"] = Color.FromArgb("#2A2A2A");
            Current.Resources["WhiteColor"] = Color.FromArgb("#1E1E1E");
        }
        else
        {
            Current.Resources["BackgroundColor"] = Color.FromArgb("#F7F7FA");
            Current.Resources["TextPrimaryColor"] = Color.FromArgb("#222222");
            Current.Resources["Black"] = Color.FromArgb("#222222");
            Current.Resources["BorderColor"] = Color.FromArgb("#E8E8EE");
            Current.Resources["Gray400"] = Color.FromArgb("#EEEEEE");
            Current.Resources["WhiteColor"] = Colors.White;
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new SignUp()));
    }
}