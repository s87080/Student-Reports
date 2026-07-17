namespace Student_Reports.AppPages;

public partial class ForgetPaswword : ContentPage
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
    public ForgetPaswword()
	{
		InitializeComponent();
	}
    private async void Next(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SecurityPin());
    }
    private async void SignIn(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignIn());
    }
    private async void SignUp(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUp());
    }
}