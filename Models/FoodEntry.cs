using SQLite;
namespace BartuBaturSevindikFinalProject.Models;
public class FoodEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Calories { get; set; }
    public double Protein { get; set; }
    public string Meal { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
}
