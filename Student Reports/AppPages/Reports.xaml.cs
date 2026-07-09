namespace Student_Reports.AppPages;

public partial class Reports : ContentPage
{
	public Reports()
	{
		InitializeComponent();
	}
	private async void PDF(object sender,EventArgs e)
	{
        await DisplayAlert(
        "Download PDF",
        "Do you want to download the PDF?",
        "Download",
        "Cancel");
    }
	private async void share(object sender,EventArgs e)
	{
        await DisplayAlert(
        "Download PDF",
        "Do you want to share this Report?",
        "Yes",
        "No");
    }
}