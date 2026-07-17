namespace Student_Reports.AppPages;

public partial class SecurityPin : ContentPage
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
    public SecurityPin()
	{
		InitializeComponent();

	}
    private async void Accept(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewPassword());
    }
    private async void SIGNUP(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUp());
    }
    private async void SendAgain(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Success",
            "OTP has been sent successfully",
            "Okey");
    }
}