namespace TvClockApp.Presentation.Organisms;

public partial class ClockSection : ContentView
{
    public static readonly BindableProperty TimeProperty =
        BindableProperty.Create(nameof(Time), typeof(string), typeof(ClockSection), string.Empty);

    public static readonly BindableProperty DateProperty =
        BindableProperty.Create(nameof(Date), typeof(string), typeof(ClockSection), string.Empty);

    public static readonly BindableProperty LocationNameProperty =
        BindableProperty.Create(nameof(LocationName), typeof(string), typeof(ClockSection), string.Empty);

    public string Time
    {
        get => (string)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public string Date
    {
        get => (string)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    public string LocationName
    {
        get => (string)GetValue(LocationNameProperty);
        set => SetValue(LocationNameProperty, value);
    }

    public ClockSection()
    {
        InitializeComponent();
    }
}