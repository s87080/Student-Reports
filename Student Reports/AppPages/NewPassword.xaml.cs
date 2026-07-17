namespace Student_Reports.AppPages;

public partial class NewPassword : ContentPage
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
    public NewPassword()
	{
		InitializeComponent();
	}
    private async void Success(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Successfuly());
    }
}