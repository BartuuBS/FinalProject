using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;

namespace BartuBaturSevindikFinalProject.Views;

public partial class ProfilePage : ContentPage
{
    // ===== numbers used for the goal suggestion =====
    private const double ProteinPerKg = 1.6;     // grams of protein per kg of body weight
    private const double ActivityFactor = 1.375; // light activity, a few workouts a week

    private readonly IFitTrackRepository _repository;

    // ===== constructor =====
    public ProfilePage(IFitTrackRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    // ===== runs every time the page is opened =====
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProfileAsync();
    }

    // ===== fill the form with the saved profile =====
    private async Task LoadProfileAsync()
    {
        var profile = await _repository.GetUserProfileAsync();

        // nothing saved yet: leave the form empty
        if (profile == null)
            return;

        NameEntry.Text = profile.Name;
        AgeEntry.Text = profile.Age.ToString();
        HeightEntry.Text = profile.Height.ToString();
        WeightEntry.Text = profile.Weight.ToString();
        CalorieGoalEntry.Text = profile.CalorieGoal.ToString();
        ProteinGoalEntry.Text = profile.ProteinGoal.ToString();
    }

    // ===== suggest goals button =====
    private async void OnSuggestGoalsClicked(object? sender, EventArgs e)
    {
        // 1. check the inputs we need
        if (!int.TryParse(AgeEntry.Text, out int age) ||
            !TryReadNumber(HeightEntry.Text, out double height) ||
            !TryReadNumber(WeightEntry.Text, out double weight) ||
            age <= 0 || height <= 0 || weight <= 0)
        {
            await DisplayAlertAsync(
                "Error",
                "Please enter your age, height and weight first.",
                "OK");
            return;
        }

        // 2. calories the body burns at rest (Mifflin-St Jeor formula)
        // the formula ends with +5 for men and -161 for women,
        // we do not ask for sex, so we use the middle value: -78
        double restingCalories = 10 * weight + 6.25 * height - 5 * age - 78;

        // 3. calculate the goals (calories are rounded to the nearest 10)
        double calorieGoal = Math.Round(restingCalories * ActivityFactor / 10) * 10;
        double proteinGoal = Math.Round(weight * ProteinPerKg);

        // 4. write them into the form, the user can still change them
        CalorieGoalEntry.Text = calorieGoal.ToString();
        ProteinGoalEntry.Text = proteinGoal.ToString();
    }

    // ===== save profile button =====
    private async void OnSaveProfileClicked(object? sender, EventArgs e)
    {
        string? name = NameEntry.Text;

        // 1. check the inputs
        if (string.IsNullOrWhiteSpace(name) ||
            !int.TryParse(AgeEntry.Text, out int age) ||
            !TryReadNumber(HeightEntry.Text, out double height) ||
            !TryReadNumber(WeightEntry.Text, out double weight) ||
            !TryReadNumber(CalorieGoalEntry.Text, out double calorieGoal) ||
            !TryReadNumber(ProteinGoalEntry.Text, out double proteinGoal) ||
            age <= 0 || height <= 0 || weight <= 0 ||
            calorieGoal <= 0 || proteinGoal <= 0)
        {
            await DisplayAlertAsync(
                "Error",
                "Please fill in all fields correctly.",
                "OK");
            return;
        }

        // 2. save to the database
        var profile = new UserProfile
        {
            Name = name,
            Age = age,
            Height = height,
            Weight = weight,
            CalorieGoal = calorieGoal,
            ProteinGoal = proteinGoal
        };
        await _repository.SaveUserProfileAsync(profile);

        // 3. tell the user
        await DisplayAlertAsync("Saved", "Your profile has been saved.", "OK");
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
