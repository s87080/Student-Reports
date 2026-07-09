using Student_Reports.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;



public partial class Dashboard : ContentPage
{
    public ObservableCollection<Activities> Activities { get; set; }
    public Dashboard()
	{
		InitializeComponent();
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

    private async void Notification(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new Notification());
    }
}