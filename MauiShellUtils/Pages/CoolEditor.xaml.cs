namespace MauiShellUtils.Pages;

public partial class CoolEditor : ContentPage
{
	public CoolEditor()
	{
		InitializeComponent();
        this.imageEditor.Source = ImageSource.FromFile("dotnet_bot.png");
    }
}