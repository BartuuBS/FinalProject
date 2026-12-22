using System.Globalization;
using BartuBaturSevindikFinalProject.Models;
using BartuBaturSevindikFinalProject.Services;

namespace BartuBaturSevindikFinalProject.Views;

public partial class WorkoutPage : ContentPage
{
    private readonly IFitTrackRepository _repository;

    // ===== constructor =====
    public WorkoutPage(IFitTrackRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    // ===== runs every time the page is opened =====
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadWorkoutEntriesAsync();
    }

    // ===== show today's exercises =====
    private async Task LoadWorkoutEntriesAsync()
    {
        var allWorkouts = await _repository.GetWorkoutEntriesAsync();
        var todaysWorkouts = allWorkouts
            .Where(w => w.Date.Date == DateTime.Today)
            .ToList();

        WorkoutList.Children.Clear();
        WorkoutCountLabel.Text = $"{todaysWorkouts.Count} exercises";

        if (todaysWorkouts.Count == 0)
        {
            WorkoutList.Children.Add(new Label
            {
                Text = "No exercises added yet.",
                Style = (Style)Application.Current!.Resources["MutedText"]
            });
            return;
        }

        foreach (var workout in todaysWorkouts)
        {
            WorkoutList.Children.Add(CreateWorkoutRow(workout));
        }
    }

    // ===== one row of the list: text on the left, delete on the right =====
    private Grid CreateWorkoutRow(WorkoutEntry workout)
    {
        var label = new Label
        {
            Text = $"{workout.ExerciseName}\n{workout.Sets} sets × {workout.Reps} reps · {workout.Weight} kg",
            Style = (Style)Application.Current!.Resources["BaseLabel"],
            VerticalOptions = LayoutOptions.Center
        };

        var deleteButton = new Button
        {
            Text = "Delete",
            Style = (Style)Application.Current!.Resources["DeleteButton"]
        };
        deleteButton.Clicked += async (sender, e) => await DeleteWorkoutAsync(workout);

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
    private async Task DeleteWorkoutAsync(WorkoutEntry workout)
    {
        // 1. ask first, a deleted entry cannot be brought back
        bool confirmed = await DisplayAlertAsync(
            "Delete",
            $"Delete {workout.ExerciseName}?",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        // 2. delete from the database, then refresh the list
        await _repository.DeleteWorkoutEntryAsync(workout);
        await LoadWorkoutEntriesAsync();
    }

    // ===== add exercise button =====
    private async void OnAddExerciseClicked(object? sender, EventArgs e)
    {
        string? exerciseName = ExerciseNameEntry.Text;

        // 1. check the inputs
        if (string.IsNullOrWhiteSpace(exerciseName) ||
            !int.TryParse(SetsEntry.Text, out int sets) ||
            !int.TryParse(RepsEntry.Text, out int reps) ||
            !TryReadNumber(WeightEntry.Text, out double weight) ||
            sets <= 0 || reps <= 0 || weight < 0)
        {
            await DisplayAlertAsync(
                "Error",
                "Please enter valid exercise details.",
                "OK");
            return;
        }

        // 2. save to the database
        var workout = new WorkoutEntry
        {
            ExerciseName = exerciseName,
            Sets = sets,
            Reps = reps,
            Weight = weight,
            Date = DateTime.Now
        };
        await _repository.AddWorkoutEntryAsync(workout);

        // 3. refresh the list and the counter
        await LoadWorkoutEntriesAsync();

        // 4. clear the form
        ExerciseNameEntry.Text = "";
        SetsEntry.Text = "";
        RepsEntry.Text = "";
        WeightEntry.Text = "";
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
