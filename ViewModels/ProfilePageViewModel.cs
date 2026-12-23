using System.Diagnostics;
using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;

namespace BartuBaturSevindikFinalProject.ViewModels;

public partial class ProfilePageViewModel : ObservableObject
{
    // numbers used for the goal suggestion
    private const double ProteinPerKg = 1.6;     // grams of protein per kg of body weight
    private const double ActivityFactor = 1.375; // light activity with a few workouts a week

    private readonly IFitTrackRepository _repository;

    // form fields that the page binds to
    // they are text because the user types text and we convert them when saving
    [ObservableProperty]
    private string _name = "";

    [ObservableProperty]
    private string _age = "";

    [ObservableProperty]
    private string _height = "";

    [ObservableProperty]
    private string _weight = "";

    [ObservableProperty]
    private string _calorieGoal = "";

    [ObservableProperty]
    private string _proteinGoal = "";

    // message under the save button
    [ObservableProperty]
    private string _statusMessage = "";

    // constructor
    public ProfilePageViewModel(IFitTrackRepository repository)
    {
        _repository = repository;
    }

    // fill the form with the saved profile
    [RelayCommand]
    private async Task LoadAsync()
    {
        StatusMessage = "";

        try
        {
            var profile = await _repository.GetUserProfileAsync();

            // leave the form empty if nothing is saved yet
            if (profile == null)
                return;

            Name = profile.Name;
            Age = profile.Age.ToString();
            Height = profile.Height.ToString();
            Weight = profile.Weight.ToString();
            CalorieGoal = profile.CalorieGoal.ToString();
            ProteinGoal = profile.ProteinGoal.ToString();
        }
        catch (SQLiteException ex)
        {
            // simple message for the user and the detail for the developer
            StatusMessage = "Could not open your profile. Open this page again or restart the app.";
            Debug.WriteLine(ex);
        }
    }

    // suggest goals button
    [RelayCommand]
    private void SuggestGoals()
    {
        // check the inputs we need
        if (!int.TryParse(Age, out int age) ||
            !TryReadNumber(Height, out double height) ||
            !TryReadNumber(Weight, out double weight) ||
            age <= 0 || height <= 0 || weight <= 0)
        {
            StatusMessage = "Please enter your age, height and weight first.";
            return;
        }

        // calories the body burns at rest with the Mifflin St Jeor formula
        // the formula adds 5 for men and subtracts 161 for women
        // we do not ask for sex so we subtract the middle value 78
        double restingCalories = 10 * weight + 6.25 * height - 5 * age - 78;

        // calculate the goals and round the calories to the nearest 10
        double calorieGoal = Math.Round(restingCalories * ActivityFactor / 10) * 10;
        double proteinGoal = Math.Round(weight * ProteinPerKg);

        // write them into the form where the user can still change them
        CalorieGoal = calorieGoal.ToString();
        ProteinGoal = proteinGoal.ToString();
        StatusMessage = "Goals suggested. Press Save Profile to keep them.";
    }

    // save profile button
    [RelayCommand]
    private async Task SaveAsync()
    {
        // check the inputs
        if (string.IsNullOrWhiteSpace(Name) ||
            !int.TryParse(Age, out int age) ||
            !TryReadNumber(Height, out double height) ||
            !TryReadNumber(Weight, out double weight) ||
            !TryReadNumber(CalorieGoal, out double calorieGoal) ||
            !TryReadNumber(ProteinGoal, out double proteinGoal) ||
            age <= 0 || height <= 0 || weight <= 0 ||
            calorieGoal <= 0 || proteinGoal <= 0)
        {
            StatusMessage = "Please fill in all fields correctly.";
            return;
        }

        // save to the database
        var profile = new UserProfile
        {
            Name = Name,
            Age = age,
            Height = height,
            Weight = weight,
            CalorieGoal = calorieGoal,
            ProteinGoal = proteinGoal
        };

        try
        {
            await _repository.SaveUserProfileAsync(profile);

            // tell the user
            StatusMessage = "Your profile has been saved.";
        }
        catch (SQLiteException ex)
        {
            // simple message for the user and the detail for the developer
            StatusMessage = "Could not save your profile. Please try again.";
            Debug.WriteLine(ex);
        }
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
