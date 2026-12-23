using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;

namespace BartuBaturSevindikFinalProject.ViewModels;

public partial class WorkoutPageViewModel : ObservableObject
{
    private readonly IFitTrackRepository _repository;

    // exercises of today that the list shows
    public ObservableCollection<WorkoutEntry> Workouts { get; } = [];

    // form fields that the page binds to
    [ObservableProperty]
    private string _exerciseName = "";

    [ObservableProperty]
    private string _sets = "";

    [ObservableProperty]
    private string _reps = "";

    [ObservableProperty]
    private string _weight = "";

    // text on the green card
    [ObservableProperty]
    private string _countText = "0 exercises";

    // message under the form
    [ObservableProperty]
    private string _statusMessage = "";

    // constructor
    public WorkoutPageViewModel(IFitTrackRepository repository)
    {
        _repository = repository;
    }

    // fill the list with the exercises of today
    [RelayCommand]
    private async Task LoadAsync()
    {
        StatusMessage = "";

        try
        {
            var allWorkouts = await _repository.GetWorkoutEntriesAsync();
            var todaysWorkouts = allWorkouts.Where(w => w.Date.Date == DateTime.Today);

            // clear and refill the same collection so the screen notices
            Workouts.Clear();
            foreach (var workout in todaysWorkouts)
            {
                Workouts.Add(workout);
            }

            CountText = $"{Workouts.Count} exercises";
        }
        catch (SQLiteException ex)
        {
            // simple message for the user and the detail for the developer
            StatusMessage = "Could not open your exercises. Open this page again or restart the app.";
            Debug.WriteLine(ex);
        }
    }

    // add exercise button
    [RelayCommand]
    private async Task AddAsync()
    {
        // check the inputs
        if (string.IsNullOrWhiteSpace(ExerciseName) ||
            !int.TryParse(Sets, out int sets) ||
            !int.TryParse(Reps, out int reps) ||
            !TryReadNumber(Weight, out double weight) ||
            sets <= 0 || reps <= 0 || weight < 0)
        {
            StatusMessage = "Please enter valid exercise details.";
            return;
        }

        // save to the database
        var workout = new WorkoutEntry
        {
            ExerciseName = ExerciseName,
            Sets = sets,
            Reps = reps,
            Weight = weight,
            Date = DateTime.Now
        };

        try
        {
            await _repository.AddWorkoutEntryAsync(workout);
        }
        catch (SQLiteException ex)
        {
            // simple message for the user and the detail for the developer
            StatusMessage = "Could not save your exercise. Please try again.";
            Debug.WriteLine(ex);
            return;
        }

        // clear the form
        ExerciseName = "";
        Sets = "";
        Reps = "";
        Weight = "";

        // refresh the list and the counter
        await LoadAsync();
    }

    // delete one exercise and refresh the list
    [RelayCommand]
    private async Task DeleteAsync(WorkoutEntry? workout)
    {
        if (workout is null)
            return;

        try
        {
            await _repository.DeleteWorkoutEntryAsync(workout);
        }
        catch (SQLiteException ex)
        {
            // simple message for the user and the detail for the developer
            StatusMessage = "Could not delete your exercise. Please try again.";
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
