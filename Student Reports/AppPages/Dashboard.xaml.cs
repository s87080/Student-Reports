using Student_Reports.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;
public partial class Dashboard : ContentPage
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

    public ObservableCollection<Activities> Activities { get; set; }
    public Dashboard()
	{
		InitializeComponent();
        LoadingOverlay.IsVisible = true;
        ContentLayout.IsVisible = false;
        Activities = new ObservableCollection<Activities>();
        BindingContext = this;
        LoadData();
	}
    private void LoadData()
    {
        Activities.Add(new Activities
        {
            Image = "group.png",
            Title = "Attendance marked for class 10-A",
            SubTitle = "Today, 08:30 AM"
        });

        Activities.Add(new Activities
        {
            Image = "reports.png",
            Title = "Marks updated for class 12-A",
            SubTitle = "Today, 11:30 AM"
        });

        Activities.Add(new Activities
        {
            Image = "user.png",
            Title = "New students added ",
            SubTitle = "Yesterday, 04:45 PM"
        });
    }



    private async void bell(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new Notification());
    }
}