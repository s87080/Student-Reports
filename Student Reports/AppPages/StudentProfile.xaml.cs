namespace Student_Reports.AppPages;

public partial class StudentProfile : ContentPage
{
	public StudentProfile()
	{
		InitializeComponent();
	}
	private async void OnBackTapped(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Students());
	}
}