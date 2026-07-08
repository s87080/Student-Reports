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
}