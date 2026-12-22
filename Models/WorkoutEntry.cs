using SQLite;
namespace BartuBaturSevindikFinalProject.Models;
public class UserProfile
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double Height { get; set; }
    public double Weight { get; set; }
    public double CalorieGoal { get; set; }
    public double ProteinGoal { get; set; }
}
