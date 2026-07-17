namespace Student_Reports.AppPages;

public partial class Reports : ContentPage
{
    //For Annimation
    private bool _isAnimated = false;


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Loader show
        LoadingOverlay.IsVisible = true;

        // Content hide
        ContentLayout.IsVisible = false;

        // Loader ko thodi der dikhao
        await Task.Delay(1000);

        // Content animation ke liye prepare
        ContentLayout.Opacity = 0;
        ContentLayout.Scale = 0.8;
        ContentLayout.IsVisible = true;

        // Loader hide
        LoadingOverlay.IsVisible = false;

        // Smooth animation
        await Task.WhenAll(
            ContentLayout.FadeTo(1, 400, Easing.CubicOut),
            ContentLayout.ScaleTo(1, 400, Easing.CubicOut)
        );
    }
    public Reports()
	{
		InitializeComponent();
        LoadingOverlay.IsVisible = true;
        ContentLayout.IsVisible = false;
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