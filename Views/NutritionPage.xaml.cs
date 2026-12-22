using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;

namespace BartuBaturSevindikFinalProject.Views;

public partial class NutritionPage : ContentPage
{
    private readonly IFitTrackRepository _repository;

    // ===== constructor =====
    public NutritionPage(IFitTrackRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    // ===== runs every time the page is opened =====
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadFoodEntriesAsync();
    }

    // ===== show today's food =====
    private async Task LoadFoodEntriesAsync()
    {
        var allFoods = await _repository.GetFoodEntriesAsync();
        var todaysFoods = allFoods
            .Where(f => f.Date.Date == DateTime.Today)
            .ToList();

        await UpdateSummaryAsync(todaysFoods);

        FoodList.Children.Clear();

        if (todaysFoods.Count == 0)
        {
            FoodList.Children.Add(new Label
            {
                Text = "No food entries yet.",
                Style = (Style)Application.Current!.Resources["MutedText"]
            });
            return;
        }

        foreach (var food in todaysFoods)
        {
            FoodList.Children.Add(CreateFoodRow(food));
        }
    }

    // ===== fill the calorie card at the top =====
    private async Task UpdateSummaryAsync(List<FoodEntry> todaysFoods)
    {
        double calories = todaysFoods.Sum(f => f.Calories);
        CaloriesTotalLabel.Text = $"{calories:0.#} kcal";

        var profile = await _repository.GetUserProfileAsync();

        // no profile yet: there is no goal to compare with
        if (profile == null)
        {
            CaloriesRemainingLabel.Text = "Set your goal in Profile";
            return;
        }

        CaloriesProgress.Progress = Math.Min(calories / profile.CalorieGoal, 1);

        if (calories > profile.CalorieGoal)
            CaloriesRemainingLabel.Text = $"{calories - profile.CalorieGoal:0.#} kcal over goal";
        else
            CaloriesRemainingLabel.Text = $"{profile.CalorieGoal - calories:0.#} kcal remaining";
    }

    // ===== one row of the list: text on the left, delete on the right =====
    private Grid CreateFoodRow(FoodEntry food)
    {
        var label = new Label
        {
            Text = $"{food.Name} - {food.Calories} kcal - {food.Protein} g protein ({food.Meal})",
            Style = (Style)Application.Current!.Resources["BaseLabel"],
            VerticalOptions = LayoutOptions.Center
        };

        var deleteButton = new Button
        {
            Text = "Delete",
            Style = (Style)Application.Current!.Resources["DeleteButton"]
        };
        deleteButton.Clicked += async (sender, e) => await DeleteFoodAsync(food);

        var row = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            }
        };
        row.Add(label, 0);
        row.Add(deleteButton, 1);
        return row;
    }

    // ===== delete button =====
    private async Task DeleteFoodAsync(FoodEntry food)
    {
        // 1. ask first, a deleted entry cannot be brought back
        bool confirmed = await DisplayAlertAsync(
            "Delete",
            $"Delete {food.Name}?",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        // 2. delete from the database, then refresh the list
        await _repository.DeleteFoodEntryAsync(food);
        await LoadFoodEntriesAsync();
    }

    // ===== add food button =====
    private async void OnAddFoodClicked(object? sender, EventArgs e)
    {
        string? foodName = FoodNameEntry.Text;
        string? meal = MealPicker.SelectedItem?.ToString();

        // 1. check the inputs
        if (string.IsNullOrWhiteSpace(meal))
        {
            await DisplayAlertAsync("Warning", "Please select a meal.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(foodName) ||
            !TryReadNumber(CaloriesEntry.Text, out double calories) ||
            !TryReadNumber(ProteinEntry.Text, out double protein) ||
            calories < 0 || protein < 0)
        {
            await DisplayAlertAsync(
                "Error",
                "Please fill in all fields correctly.",
                "OK");
            return;
        }

        // 2. save to the database
        var food = new FoodEntry
        {
            Name = foodName,
            Calories = calories,
            Protein = protein,
            Meal = meal,
            Date = DateTime.Now
        };
        await _repository.AddFoodEntryAsync(food);

        // 3. refresh the list
        await LoadFoodEntriesAsync();

        // 4. clear the form
        FoodNameEntry.Text = "";
        CaloriesEntry.Text = "";
        ProteinEntry.Text = "";
        MealPicker.SelectedItem = null;
    }

    // ===== text to number: accepts both 72.5 and 72,5 =====
    private static bool TryReadNumber(string? text, out double number)
    {
        return double.TryParse(
            (text ?? "").Replace(',', '.'),
            CultureInfo.InvariantCulture,
            out number);
    }

    // ===== navbar buttons =====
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
