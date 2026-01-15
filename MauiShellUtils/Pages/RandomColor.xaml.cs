namespace MauiShellUtils.Pages;

public partial class RandomColor : ContentPage
{
    public RandomColor()
    {
        InitializeComponent();
    }

    private void Slider_ValueChanging(object sender, Telerik.Maui.ValueChangingEventArgs e)
    {
        var r = rSlider.Value;
        var g = gSlider.Value;
        var b = bSlider.Value;
        var color = Color.FromRgb(r, g, b);

        GeneratedColor.Background = color;
        HexColor.Text = $"#{(int)(r * 255):X2}{(int)(g * 255):X2}{(int)(b * 255):X2}";
    }
}
