namespace Student_Reports.AppPages;

public partial class AddStudents : ContentPage
{
	public AddStudents()
	{
		InitializeComponent();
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

            // Student Page par Navigate
            await Navigation.PushAsync(new Students());
            // Agar Shell use kar rahe ho to:
            // await Shell.Current.GoToAsync(nameof(Students));
        }
    }
}