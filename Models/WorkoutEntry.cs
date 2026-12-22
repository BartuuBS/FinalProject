using SQLite;
namespace BartuBaturSevindikFinalProject.Models;
public class WorkoutEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public int Sets { get; set; }
    public int Reps { get; set; }
    public double Weight { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;

    // text for the list that is not saved to the database
    [Ignore]
    public string Details => $"{Sets} sets × {Reps} reps · {Weight} kg";
}