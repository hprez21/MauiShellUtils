namespace MauiShellUtils;

public partial class MyShell : Shell
{
	public MyShell()
	{
		InitializeComponent();
	}

    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("///WordCounter");
    }
}