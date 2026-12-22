using BartuBaturSevindikFinalProject.Models;
namespace BartuBaturSevindikFinalProject.Services;
public interface IFitTrackRepository
{
    Task InitializeAsync();
    // food operations
    Task<List<FoodEntry>> GetFoodEntriesAsync();
    Task AddFoodEntryAsync(FoodEntry food);
    Task DeleteFoodEntryAsync(FoodEntry food);
    // workout operations
    Task<List<WorkoutEntry>> GetWorkoutEntriesAsync();
    Task AddWorkoutEntryAsync(WorkoutEntry workout);
    Task DeleteWorkoutEntryAsync(WorkoutEntry workout);
    // profile operations
    Task<UserProfile?> GetUserProfileAsync();
    Task SaveUserProfileAsync(UserProfile profile);
}
