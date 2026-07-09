using Student_Reports.Models;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;

public partial class Attendance : ContentPage
{
    public ObservableCollection<TotalStudents> AllTotalStudents { get; set; }
    public Attendance()
	{
		InitializeComponent();
        AllTotalStudents = new ObservableCollection<TotalStudents>
		{
			new TotalStudents
			{
				StudentName = "Aarav Sharma",
				RollNo = "101",
				Status = "Present",
				button = "▼"

			},
			new TotalStudents		
			{
				StudentName = "Ananya Goyal",
				RollNo = "102",
				Status = "Present",
				button = "▼"
				

			},
			new TotalStudents
			{
				StudentName = "Rohan Verma",
				RollNo = "103",
				Status = "Leave",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Siya Patel",
				RollNo = "104",
				Status = "Present",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Kabir Singh",
				RollNo = "105",
				Status = "Absent",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Meera Gupta",
				RollNo = "106",
				Status = "Present",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Aditya",
				RollNo = "107",
				Status = "Absent",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Aman",
				RollNo = "108",
				Status = "Present",
				button = "▼"

			},
			new TotalStudents
			{
				StudentName = "Payal",
				RollNo = "109",
				Status = "Absent",
				button = "▼"

			},
		};
		BindingContext = this;

	}
	private async void Saaave(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new AttendanceReport());
	}
	private async void OnBackTapped(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Dashboard());
	}
    private void OpenPicker(object sender, TappedEventArgs e)
    {
        ClassPicker.Focus();
    }

    private void ClassPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ClassPicker.SelectedItem != null)
        {
            ClassLabel.Text = ClassPicker.SelectedItem.ToString();
        }
    }
}