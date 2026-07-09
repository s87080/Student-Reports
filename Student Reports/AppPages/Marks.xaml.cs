namespace Student_Reports.AppPages;

public partial class Marks : ContentPage
{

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