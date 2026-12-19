namespace StudentHub;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}
	private async void OnAddStudentClicked(
		object sender, EventArgs e)
	{
		await DisplayAlertAsync(
			"Add student",
			"Connect this action to the registration page.",
			"OK");
	}
	private void OnRefreshClicked(
		object sender, EventArgs e)
	{
		StatusLabel.Text =
			$"Overview refreshed at {DateTime.Now:T}.";
	}
}