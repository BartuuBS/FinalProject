using BartuBaturSevindikFinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BartuBaturSevindikFinalProject.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly IFitTrackRepository _repository;

    // calorie card
    [ObservableProperty]
    private string _caloriesText = "0 kcal";

    [ObservableProperty]
    private string _calorieGoalText = "";

    [ObservableProperty]
    private double _caloriesProgress;

    [ObservableProperty]
    private string _caloriesRemainingText = "";

    // protein card
    [ObservableProperty]
    private string _proteinText = "0 g";

    [ObservableProperty]
    private string _proteinGoalText = "";

    [ObservableProperty]
    private double _proteinProgress;

    [ObservableProperty]
    private string _proteinRemainingText = "";

    // constructor
    public MainPageViewModel(IFitTrackRepository repository)
    {
        _repository = repository;
    }

    // fill the calorie and protein cards
    [RelayCommand]
    private async Task LoadAsync()
    {
        // add up the food of today
        var allFoods = await _repository.GetFoodEntriesAsync();
        var todaysFoods = allFoods
            .Where(f => f.Date.Date == DateTime.Today)
            .ToList();

        double calories = todaysFoods.Sum(f => f.Calories);
        double protein = todaysFoods.Sum(f => f.Protein);

        CaloriesText = $"{calories:0.#} kcal";
        ProteinText = $"{protein:0.#} g";

        // read the goals from the profile
        var profile = await _repository.GetUserProfileAsync();

        // without a profile there is no goal to compare with
        if (profile is null)
        {
            CalorieGoalText = "No goal yet";
            CaloriesRemainingText = "Set your goal in Profile";
            ProteinGoalText = "No goal yet";
            ProteinRemainingText = "Set your goal in Profile";
            return;
        }

        // compare the totals with the goals
        CalorieGoalText = $"of {profile.CalorieGoal:0.#} kcal";
        CaloriesProgress = Math.Min(calories / profile.CalorieGoal, 1);
        CaloriesRemainingText = RemainingText(calories, profile.CalorieGoal, "kcal");

        ProteinGoalText = $"of {profile.ProteinGoal:0.#} g";
        ProteinProgress = Math.Min(protein / profile.ProteinGoal, 1);
        ProteinRemainingText = RemainingText(protein, profile.ProteinGoal, "g");
    }

    // text for the remaining amount or the amount over the goal
    private static string RemainingText(double total, double goal, string unit)
    {
        if (total > goal)
            return $"{total - goal:0.#} {unit} over goal";

        return $"{goal - total:0.#} {unit} remaining";
    }
}
