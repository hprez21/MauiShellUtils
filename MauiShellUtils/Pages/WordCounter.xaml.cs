namespace MauiShellUtils.Pages;

public partial class WordCounter : ContentPage
{
	public WordCounter()
	{
		InitializeComponent();
	}
    private void WordsInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        var newText = e.NewTextValue;
        int wordCount = CountWords(newText);
        WordCountLabel.Text = $"{wordCount} Words";

    }

    // Method to count words in a given text
    private int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }
        var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }

}