namespace BartuBaturSevindikFinalProject.Views;

public partial class WorkoutPage : ContentPage
{
    public WorkoutPage()
    {
        InitializeComponent();
    }

    private async void OnAddExerciseClicked(object? sender, EventArgs e)
    {
        string? exerciseName = ExerciseNameEntry.Text;
        string? setsText = SetsEntry.Text;
        string? repsText = RepsEntry.Text;
        string? weightText = WeightEntry.Text;

        if (string.IsNullOrWhiteSpace(exerciseName) ||
            !int.TryParse(setsText, out int sets) ||
            !int.TryParse(repsText, out int reps) ||
            !double.TryParse(weightText, out double weight) ||
            sets <= 0 || reps <= 0 || weight < 0)
        {
            await DisplayAlertAsync(
                "Error",
                "Please enter valid exercise details.",
                "OK");
            return;
        }
        if (WorkoutList.Children.Count == 1 &&
            WorkoutList.Children[0] is Label label &&
            label.Text == "No exercises added yet.")
        {
            WorkoutList.Children.Clear();
        }
        WorkoutList.Children.Add(new Label
        {
            Text = $"{exerciseName}\n{sets} sets × {reps} reps · {weight} kg",
            TextColor = Color.FromArgb("#DAFFEF"),
            FontSize = 14
        });
        WorkoutCountLabel.Text =
            $"{WorkoutList.Children.Count} exercises";
        ExerciseNameEntry.Text = "";
        SetsEntry.Text = "";
        RepsEntry.Text = "";
        WeightEntry.Text = "";
    }
}