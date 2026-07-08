namespace Student_Reports.AppPages;

public partial class NewPassword : ContentPage
{
	public NewPassword()
	{
		InitializeComponent();
	}
    private async void Success(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Successfuly());
    }
}