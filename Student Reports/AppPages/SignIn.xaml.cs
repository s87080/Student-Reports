namespace Student_Reports.AppPages;

public partial class SignIn : ContentPage
{
    //For Annimation
    private bool _isAnimated = false;

    //Animation
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MainLayout.Opacity = 0.5;
        MainLayout.Scale = 0.5;

        await Task.WhenAll(
            MainLayout.ScaleTo(1, 500, Easing.CubicOut),
            MainLayout.FadeTo(1, 500)
        );
    }
    public SignIn()
    {
        InitializeComponent();
    }
    private async void OnForget(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ForgetPaswword());
    }
    private async void SignUp(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUp());
    }
    private async void Sign(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUp());
    }
    private void GoToDashboard(object sender, EventArgs e)
    {
        Application.Current.Windows[0].Page = new AppShell();
    }
}