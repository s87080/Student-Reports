using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;

public partial class Notification : ContentPage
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
    public ObservableCollection<Student_Reports.Models.NotificationModel> AllNotification { get; set; }

    public Notification()
    {
        InitializeComponent();
        LoadingOverlay.IsVisible = true;
        ContentLayout.IsVisible = false;

        AllNotification = new ObservableCollection<Student_Reports.Models.NotificationModel>
        {
            new Student_Reports.Models.NotificationModel
            {
                Title = "Student Added",
                SubTitle = "Aarav Sharma has been added.",
                Time = "🕒 10:25 AM",
                Image = "man.png"
            },
            new Student_Reports.Models.NotificationModel
            {
                Title = "Report Updated",
                SubTitle = "Monthly report updated.",
                Time = "🕒 09:15 AM",
                Image = "man.png"
            },
            new Student_Reports.Models.NotificationModel
            {
                Title = "Report Updated",
                SubTitle = "Monthly report updated.",
                Time = "🕒 09:15 AM",
                Image = "man.png"
            },
            new Student_Reports.Models.NotificationModel
            {
                Title = "Report Updated",
                SubTitle = "Monthly report updated.",
                Time = "🕒 09:15 AM",
                Image = "man.png"
            },
            new Student_Reports.Models.NotificationModel
            {
                Title = "Report Updated",
                SubTitle = "Monthly report updated.",
                Time = "🕒 09:15 AM",
                Image = "man.png"
            }
        };

        BindingContext = this;
    }
}