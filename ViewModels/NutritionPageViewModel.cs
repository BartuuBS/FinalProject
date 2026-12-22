using System.Collections.ObjectModel;
using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BartuBaturSevindikFinalProject.ViewModels;

public partial class NutritionPageViewModel : ObservableObject
{
    private readonly IFitTrackRepository _repository;

    // food of today that the list shows
    public ObservableCollection<FoodEntry> Foods { get; } = [];

    // form fields that the page binds to
    [ObservableProperty]
    private string _foodName = "";

    [ObservableProperty]
    private string _calories = "";

    [ObservableProperty]
    private string _protein = "";

    [ObservableProperty]
    private string? _selectedMeal;

    // calorie card at the top
    [ObservableProperty]
    private string _caloriesTotalText = "0 kcal";

    [ObservableProperty]
    private double _caloriesProgress;

    [ObservableProperty]
    private string _caloriesRemainingText = "";

    // message under the form
    [ObservableProperty]
    private string _statusMessage = "";

    // constructor
    public NutritionPageViewModel(IFitTrackRepository repository)
    {
        _repository = repository;
    }

    // fill the list with the food of today
    [RelayCommand]
    private async Task LoadAsync()
    {
        StatusMessage = "";

        var allFoods = await _repository.GetFoodEntriesAsync();
        var todaysFoods = allFoods.Where(f => f.Date.Date == DateTime.Today);

        // clear and refill the same collection so the screen notices
        Foods.Clear();
        foreach (var food in todaysFoods)
        {
            Foods.Add(food);
        }

        await UpdateSummaryAsync();
    }

    // fill the calorie card
    private async Task UpdateSummaryAsync()
    {
        double total = Foods.Sum(f => f.Calories);
        CaloriesTotalText = $"{total:0.#} kcal";

        var profile = await _repository.GetUserProfileAsync();

        // without a profile there is no goal to compare with
        if (profile is null)
        {
            CaloriesRemainingText = "Set your goal in Profile";
            return;
        }

        CaloriesProgress = Math.Min(total / profile.CalorieGoal, 1);

        if (total > profile.CalorieGoal)
            CaloriesRemainingText = $"{total - profile.CalorieGoal:0.#} kcal over goal";
        else
            CaloriesRemainingText = $"{profile.CalorieGoal - total:0.#} kcal remaining";
    }

    // add food button
    [RelayCommand]
    private async Task AddAsync()
    {
        // check the inputs
        if (string.IsNullOrWhiteSpace(SelectedMeal))
        {
            StatusMessage = "Please select a meal.";
            return;
        }

        if (string.IsNullOrWhiteSpace(FoodName) ||
            !TryReadNumber(Calories, out double calories) ||
            !TryReadNumber(Protein, out double protein) ||
            calories < 0 || protein < 0)
        {
            StatusMessage = "Please fill in all fields correctly.";
            return;
        }

        // save to the database
        var food = new FoodEntry
        {
            Name = FoodName,
            Calories = calories,
            Protein = protein,
            Meal = SelectedMeal,
            Date = DateTime.Now
        };
        await _repository.AddFoodEntryAsync(food);

        // clear the form
        FoodName = "";
        Calories = "";
        Protein = "";
        SelectedMeal = null;

        // refresh the list and the calorie card
        await LoadAsync();
    }

    // delete one food and refresh the list
    [RelayCommand]
    private async Task DeleteAsync(FoodEntry? food)
    {
        if (food is null)
            return;

        await _repository.DeleteFoodEntryAsync(food);
        await LoadAsync();
    }

    // turn text into a number and accept both dot and comma
    private static bool TryReadNumber(string? text, out double number)
    {
        return double.TryParse(
            (text ?? "").Replace(',', '.'),
            CultureInfo.InvariantCulture,
            out number);
    }
}
