namespace Student_Reports.AppPages;

public partial class ForgetPaswword : ContentPage
{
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