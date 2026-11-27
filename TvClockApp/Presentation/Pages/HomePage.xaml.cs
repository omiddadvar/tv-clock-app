using TvClockApp.Application.ViewModels;

namespace TvClockApp.Presentation.Pages;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _vm;

    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _vm.AttachTimer(Dispatcher.CreateTimer());
        _vm.Load();
        _vm.Start();
    }

    protected override void OnDisappearing()
    {
        _vm.Stop();
        base.OnDisappearing();
    }
}