namespace TvClockApp.Presentation.Atoms;

public partial class TimeLabel : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(
            nameof(Text),
            typeof(string),
            typeof(TimeLabel),
            string.Empty);

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public TimeLabel()
    {
        InitializeComponent();
    }
}