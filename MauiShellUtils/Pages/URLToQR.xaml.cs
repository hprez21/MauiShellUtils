namespace MauiShellUtils.Pages;

public partial class URLToQR : ContentPage
{
    public URLToQR()
    {
        InitializeComponent();
    }

    private void GenerateQR_Clicked(object sender, EventArgs e)
    {
        QRCode.Value = URLEntry.Text;
        QRCode.IsVisible = true;
    }
}
