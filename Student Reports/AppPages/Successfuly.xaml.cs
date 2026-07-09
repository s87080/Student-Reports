namespace Student_Reports.AppPages;

public partial class Successfuly : ContentPage
{
	public Successfuly()
	{
		InitializeComponent();
	}
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await Task.Delay(300);
		 Application.Current.MainPage= new NavigationPage(new Dashboard());
	}
}
