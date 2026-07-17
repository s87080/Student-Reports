namespace Student_Reports.AppPages;

public partial class Marks : ContentPage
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
    public Marks()
	{
		InitializeComponent();
	}

    private void OpenClassPicker(object sender, TappedEventArgs e)
    {
        ClassPicker.Focus();
    }

    private void OpenStudentPicker(object sender, TappedEventArgs e)
    {
        StudentPicker.Focus();
    }

    private void OpenExamPicker(object sender, TappedEventArgs e)
    {
        ExamPicker.Focus();
    }

    private void ClassChanged(object sender, EventArgs e)
    {
        if (ClassPicker.SelectedItem != null)
            ClassLabel.Text = ClassPicker.SelectedItem.ToString();
    }

    private void StudentChanged(object sender, EventArgs e)
    {
        if (StudentPicker.SelectedItem != null)
            StudentLabel.Text = StudentPicker.SelectedItem.ToString();
    }

    private void ExamChanged(object sender, EventArgs e)
    {
        if (ExamPicker.SelectedItem != null)
            ExamLabel.Text = ExamPicker.SelectedItem.ToString();
    }
}