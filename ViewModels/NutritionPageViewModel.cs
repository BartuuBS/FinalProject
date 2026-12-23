using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;

namespace BartuBaturSevindikFinalProject.ViewModels;

public partial class NutritionPageViewModel : ObservableObject
{
    private readonly IFitTrackRepository _repository;

    // all food of today
    private List<FoodEntry> _todaysFoods = [];

    // food that the list shows after the search
    public ObservableCollection<FoodEntry> Foods { get; } = [];

    // form field
    [ObservableProperty]
    private string _foodName = "";

    [ObservableProperty]
    private string _calories = "";

    [ObservableProperty]
    private string _protein = "";

    [ObservableProperty]
    private string? _selectedMeal;

    // text in the search bar
    [ObservableProperty]
    private string _searchText = "";

    // text shown when the list is empty
    [ObservableProperty]
    private string _emptyText = "";

    [ObservableProperty]
    private string _caloriesTotalText = "0 kcal";

    [ObservableProperty]
    private double _caloriesProgress;

    [ObservableProperty]
    private string _caloriesRemainingText = "";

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

        try
        {
            var allFoods = await _repository.GetFoodEntriesAsync();
            _todaysFoods = allFoods
                .Where(f => f.Date.Date == DateTime.Today)
                .ToList();

            // start with an empty list and fill it again
            Foods.Clear();
            ShowFoods();

            await UpdateSummaryAsync();
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Could not open your food list. Open this page again or restart the app.";
            Debug.WriteLine(ex);
        }
    }

    // runs every time the text in the search bar changes
    partial void OnSearchTextChanged(string value)
    {
        ShowFoods();
    }

    // show only the food whose name contains the search text
    private void ShowFoods()
    {
        string search = (SearchText ?? "").Trim();
        int position = 0;

        foreach (var food in _todaysFoods)
        {
            // an empty search text matches every food
            bool matches = food.Name.Contains(
                search, StringComparison.OrdinalIgnoreCase);

            if (!matches)
            {
                Foods.Remove(food);
                continue;
            }

            // add the row back if it was hidden
            if (!Foods.Contains(food))
                Foods.Insert(position, food);

            position++;
        }

        // tell the user why the list is empty
        if (_todaysFoods.Count == 0)
            EmptyText = "No food entries yet.";
        else if (Foods.Count == 0)
            EmptyText = "No food found.";
        else
            EmptyText = "";
    }

    // fill the calorie card with all food of today even during a search
    private async Task UpdateSummaryAsync()
    {
        double total = _todaysFoods.Sum(f => f.Calories);
        CaloriesTotalText = $"{total:0.#} kcal";

        var profile = await _repository.GetUserProfileAsync();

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

        try
        {
            await _repository.AddFoodEntryAsync(food);
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Could not save your food. Please try again.";
            Debug.WriteLine(ex);
            return;
        }

        FoodName = "";
        Calories = "";
        Protein = "";
        SelectedMeal = null;

        SearchText = "";

        await LoadAsync();
    }

    // delete one food and refresh the list
    [RelayCommand]
    private async Task DeleteAsync(FoodEntry? food)
    {
        if (food is null)
            return;
        try
        {
            await _repository.DeleteFoodEntryAsync(food);
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Could not delete your food. Please try again.";
            Debug.WriteLine(ex);
            return;
        }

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
