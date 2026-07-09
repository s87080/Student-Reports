namespace Student_Reports.AppPages;

public partial class SecurityPin : ContentPage
{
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