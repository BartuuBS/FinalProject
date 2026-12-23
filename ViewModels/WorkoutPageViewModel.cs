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

    // all exercises of today
    private List<WorkoutEntry> _todaysWorkouts = [];

    // exercises that the list shows after the search
    public ObservableCollection<WorkoutEntry> Workouts { get; } = [];

    // form fields
    [ObservableProperty]
    private string _exerciseName = "";

    [ObservableProperty]
    private string _sets = "";

    [ObservableProperty]
    private string _reps = "";

    [ObservableProperty]
    private string _weight = "";

    // text in the search bar
    [ObservableProperty]
    private string _searchText = "";

    // text shown when the list is empty
    [ObservableProperty]
    private string _emptyText = "";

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
            _todaysWorkouts = allWorkouts
                .Where(w => w.Date.Date == DateTime.Today)
                .ToList();

            CountText = $"{_todaysWorkouts.Count} exercises";

            // start with an empty list and fill it again
            Workouts.Clear();
            ShowWorkouts();
        }
        catch (SQLiteException ex)
        {
            StatusMessage = "Could not open your exercises. Open this page again or restart the app.";
            Debug.WriteLine(ex);
        }
    }

    // runs every time the text in the search bar changes
    partial void OnSearchTextChanged(string value)
    {
        ShowWorkouts();
    }

    // show only the exercises whose name contains the search text
    private void ShowWorkouts()
    {
        string search = (SearchText ?? "").Trim();
        int position = 0;

        foreach (var workout in _todaysWorkouts)
        {
            // an empty search text matches every exercise
            bool matches = workout.ExerciseName.Contains(
                search, StringComparison.OrdinalIgnoreCase);

            if (!matches)
            {
                Workouts.Remove(workout);
                continue;
            }

            // add the row back if it was hidden
            if (!Workouts.Contains(workout))
                Workouts.Insert(position, workout);

            position++;
        }

        // tell the user why the list is empty
        if (_todaysWorkouts.Count == 0)
            EmptyText = "No exercises added yet.";
        else if (Workouts.Count == 0)
            EmptyText = "No exercises found.";
        else
            EmptyText = "";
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
            StatusMessage = "Could not save your exercise. Please try again.";
            Debug.WriteLine(ex);
            return;
        }

        // clear the form
        ExerciseName = "";
        Sets = "";
        Reps = "";
        Weight = "";

        SearchText = "";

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
