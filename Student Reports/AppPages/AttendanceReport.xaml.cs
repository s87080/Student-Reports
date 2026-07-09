using Microsoft.Maui.Graphics;
using Student_Reports.Models;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;

public partial class AttendanceReport : ContentPage
{
    private async void Back(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Attendance());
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
    public ObservableCollection<StudentPercentage> AllStudents { get; set; }

    public AttendanceReport()
    {
        InitializeComponent();
        AllStudents = new ObservableCollection<StudentPercentage>
        {
          new StudentPercentage
          {
              Student = "Aarav Sharma",
              Percentage = "80%"
          },
          new StudentPercentage
          {
              Student = "Ananya Goyal",
              Percentage = "90%"
          },
          new StudentPercentage    
          {
              Student = "Ananya Goyal",
              Percentage = "90%"
          },
          new StudentPercentage     
            {
                Student = "Rohan Verma",
                Percentage = "70%"
            },
            new StudentPercentage
            {
                Student = "Siya Patel",
                Percentage = "85%"
            },
            new StudentPercentage
            {
                Student = "Siya Patel",
                Percentage = "85%"
            },
            new StudentPercentage
            {
                Student = "Kabir Singh",
                Percentage = "60%"
            },


        };

        BindingContext = this;
        AttendanceGraph.Drawable = new AttendanceDrawable();
    }
}

public class AttendanceDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF rect)
    {
        float stroke = 18;

        float size = Math.Min(rect.Width, rect.Height) - stroke;

        float x = (rect.Width - size) / 2;
        float y = (rect.Height - size) / 2;

        canvas.StrokeSize = stroke;

        // Light Green Background Circle
        canvas.StrokeColor = Color.FromArgb("#A7E3B0");
        canvas.DrawEllipse(x, y, size, size);

        // Green Arc (80%)
        canvas.StrokeColor = Color.FromArgb("#6CCB7A");
        canvas.DrawArc(
            x,
            y,
            size,
            size,
            -90,
            288,
            false,
            false);

        // Red Arc (20%)
        canvas.StrokeColor = Color.FromArgb("#E96A6A");
        canvas.DrawArc(
            x,
            y,
            size,
            size,
            198,
            72,
            false,
            false);
    }
}