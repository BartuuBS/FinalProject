using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.ViewModels;

namespace BartuBaturSevindikFinalProject.Views;

public partial class NutritionPage : ContentPage
{
    private readonly NutritionPageViewModel _viewModel;

    // constructor that connects the page to its ViewModel
    public NutritionPage(NutritionPageViewModel viewModel)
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

    // delete button of a row
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        // find the food of the tapped row
        if (sender is not Button { CommandParameter: FoodEntry food })
            return;

        // ask first because a deleted entry cannot be brought back
        bool confirmed = await DisplayAlertAsync(
            "Delete",
            $"Delete {food.Name}?",
            "Delete",
            "Cancel");

        // the ViewModel does the real work
        if (confirmed)
            await _viewModel.DeleteCommand.ExecuteAsync(food);
    }

    // navbar buttons
    private async void OnHomeClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async void OnNutritionClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//NutritionPage");
    }

    private async void OnWorkoutClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WorkoutPage");
    }

    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }
}
