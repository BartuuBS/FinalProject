using BartuBaturSevindikFinalProject.Services;

namespace BartuBaturSevindikFinalProject.Views;
 
public partial class MainPage : ContentPage
{
    private readonly IFitTrackRepository _repository;

    // ===== constructor =====
    public MainPage(IFitTrackRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    // ===== runs every time the page is opened =====
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSummaryAsync();
    }

    // ===== fill the calorie and protein cards =====
    private async Task LoadSummaryAsync()
    {
        // 1. add up today's food
        var allFoods = await _repository.GetFoodEntriesAsync();
        var todaysFoods = allFoods
            .Where(f => f.Date.Date == DateTime.Today)
            .ToList();

        double calories = todaysFoods.Sum(f => f.Calories);
        double protein = todaysFoods.Sum(f => f.Protein);

        CaloriesLabel.Text = $"{calories:0.#} kcal";
        ProteinLabel.Text = $"{protein:0.#} g";

        // 2. read the goals from the profile
        var profile = await _repository.GetUserProfileAsync();

        // no profile yet: there is no goal to compare with
        if (profile == null)
        {
            CalorieGoalLabel.Text = "No goal yet";
            CaloriesRemainingLabel.Text = "Set your goal in Profile";
            ProteinGoalLabel.Text = "No goal yet";
            ProteinRemainingLabel.Text = "Set your goal in Profile";
            return;
        }

        // 3. compare the totals with the goals
        CalorieGoalLabel.Text = $"of {profile.CalorieGoal:0.#} kcal";
        CaloriesProgress.Progress = Math.Min(calories / profile.CalorieGoal, 1);
        CaloriesRemainingLabel.Text = RemainingText(calories, profile.CalorieGoal, "kcal");

        ProteinGoalLabel.Text = $"of {profile.ProteinGoal:0.#} g";
        ProteinProgress.Progress = Math.Min(protein / profile.ProteinGoal, 1);
        ProteinRemainingLabel.Text = RemainingText(protein, profile.ProteinGoal, "g");
    }

    // ===== "550 kcal remaining" or "120 kcal over goal" =====
    private static string RemainingText(double total, double goal, string unit)
    {
        if (total > goal)
            return $"{total - goal:0.#} {unit} over goal";

        return $"{goal - total:0.#} {unit} remaining";
    }
 
    // ===== quick access buttons =====
    private async void OnNutritionClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//NutritionPage");
    }
 
    private async void OnWorkoutClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WorkoutPage");
    }
 
    // ===== navbar buttons =====
    private async void OnHomeClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
 
    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }
}
 