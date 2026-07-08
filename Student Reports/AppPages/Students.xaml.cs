using Student_Reports.Models;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;

public partial class Students : ContentPage
{
    private ObservableCollection<Student> AllStudents;
    private ObservableCollection<Student> FilterStudents;

    
    public Students()
	{
		InitializeComponent();

        AllStudents = new ObservableCollection<Student>
        {
           
             new Student
            {
                Name = "Aarav Sharma",
                RollNo = "101",
                Class = "10-A",
                Section = "10-A",
                Image = "man.png"
            },
            new Student
            {
                Name = "Ananya Gupta",
                RollNo = "102",
                Class = "10-A",
                Section = "10-A",
                Image = "woman.png"
            }, 
            new Student
            {
                Name = "Rohan Verma",
                RollNo = "103",
                Class = "11-A",
                Section = "11-A",
                Image = "man.png"
            },
            new Student
            {
                Name = "Siya Patel",
                RollNo = "104",
                Class = "11-A",
                Section = "11-A",
                Image = "woman.png"
            },
            new Student
            {
                Name = "Kabir Singh",
                RollNo = "105",
                Class = "11-A",
                Section = "11-A",
                Image = "man.png"
            },
            new Student
            {
                Name = "Meera Iyer",
                RollNo = "106",
                Class = "11-A",
                Section = "11-A",
                Image = "woman.png"
            },
            new Student
            {
                Name = "Mohit",
                RollNo = "107",
                Class = "12-A",
                Section = "12-A",
                Image = "man.png"
            }

        };

        FilterStudents = new ObservableCollection<Student>(AllStudents);

        StudentCollection.ItemsSource = FilterStudents;

    }
    private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue?.Trim().ToLower() ?? "";

        FilterStudents.Clear();

        foreach (var student in AllStudents)
        {
            if (string.IsNullOrWhiteSpace(searchText) ||
                student.Name.ToLower().Contains(searchText))
            {
                FilterStudents.Add(student);
            }
        }
    }

    private async void OnAddStudents(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddStudents ());
    }
    private async void OnStudentTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StudentProfile ());
    }
}