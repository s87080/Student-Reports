namespace Student_Reports.AppPages;

public partial class AddStudents : ContentPage
{
    //For Annimation
    private bool _isAnimated = false;

    //Animation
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
    public AddStudents()
	{
		InitializeComponent();
        LoadingOverlay.IsVisible = true;
        ContentLayout.IsVisible = false;
    }
    private async void Submit_Clicked(object sender, TappedEventArgs e)
    {
        // First Alert
        bool result = await DisplayAlert(
            "Submit Student",
            "Are you sure you want to submit this student?",
            "Yes",
            "No");

        if (result)
        {
            // Success Alert
            await DisplayAlert(
                "Success",
                "Student added successfully.",
                "OK");

            await Navigation.PushAsync(new Students());
          
        }
    }
    private async void OnBackTaped(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new Students());
    }
}