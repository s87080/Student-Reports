namespace Student_Reports;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Navigating += AppShell_Navigating;
        Navigated += AppShell_Navigated;
    }

    private async void AppShell_Navigating(object sender, ShellNavigatingEventArgs e)
    {
        if (CurrentPage != null)
            CurrentPage.IsBusy = true;

        await Task.Delay(500);
    }

    private void AppShell_Navigated(object sender, ShellNavigatedEventArgs e)
    {
        if (CurrentPage != null)
            CurrentPage.IsBusy = false;
    }
}