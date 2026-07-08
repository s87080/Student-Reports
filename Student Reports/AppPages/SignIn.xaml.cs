namespace Student_Reports.AppPages;

public partial class SignIn : ContentPage
{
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