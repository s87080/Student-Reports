using Microsoft.Maui.Graphics;
using Student_Reports.Models;
using System.Collections.ObjectModel;

namespace Student_Reports.AppPages;

public partial class AttendanceReport : ContentPage
{
    //For Annimation
    private bool _isAnimated = true;

    //Animation
    //protected override async void OnAppearing()
    //{
    //    base.OnAppearing();

    //    MainLayout.Opacity = 0.5;
    //    MainLayout.Scale = 0.5;

    //    await Task.WhenAll(
    //        MainLayout.ScaleTo(1, 500, Easing.CubicOut),
    //        MainLayout.FadeTo(1, 500)
    //    );
    //}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_isAnimated)
        {
            _isAnimated = true; // Agli baar ke liye disable kar diya

            MainLayout.Opacity = 0.5;
            MainLayout.Scale = 0.8;

            await Task.WhenAll(
                MainLayout.ScaleTo(1, 400, Easing.CubicOut),
                MainLayout.FadeTo(1, 400)
            );
        }
        else
        {
            // Back aane par direct full opacity aur scale par show karega, bina animation ke glitch hue.
            MainLayout.Opacity = 1.0;
            MainLayout.Scale = 1.0;
        }
    }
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