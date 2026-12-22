using BartuBaturSevindikFinalProject.ViewModels;

namespace BartuBaturSevindikFinalProject.Views;

public partial class MainPage : ContentPage
{
    private readonly MainPageViewModel _viewModel;

    // constructor that connects the page to its ViewModel
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // runs every time the page is opened
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    // quick access buttons
    private async void OnNutritionClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//NutritionPage");
    }
 
    private async void OnWorkoutClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WorkoutPage");
    }
 
    // navbar buttons
    private async void OnHomeClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
 
    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }
}
 