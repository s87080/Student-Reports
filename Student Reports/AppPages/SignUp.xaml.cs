namespace Student_Reports.AppPages;

public partial class SignUp : ContentPage
{
	public SignUp()
	{
		InitializeComponent();
	}
	private async void SignUpToSignIn(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new SignIn());
	}
	private async void LOGIN(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new SignIn());
	}
}