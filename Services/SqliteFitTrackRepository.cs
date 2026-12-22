using SQLite;
using BartuBaturSevindikFinalProject.Models;
namespace BartuBaturSevindikFinalProject.Services;

public class SqliteFitTrackRepository : IFitTrackRepository
{
    private readonly SQLiteAsyncConnection _database;
    public SqliteFitTrackRepository()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "fittrack.db3");

        _database = new SQLiteAsyncConnection(databasePath);
    }
    public async Task InitializeAsync()
    {
        await _database.CreateTableAsync<FoodEntry>();
        await _database.CreateTableAsync<WorkoutEntry>();
        await _database.CreateTableAsync<UserProfile>();
    }
    // food operations
    public async Task<List<FoodEntry>> GetFoodEntriesAsync()
    {
        return await _database.Table<FoodEntry>().ToListAsync();
    }
    public async Task AddFoodEntryAsync(FoodEntry food)
    {
        await _database.InsertAsync(food);
    }
    public async Task DeleteFoodEntryAsync(FoodEntry food)
    {
        await _database.DeleteAsync(food);
    }
    // workout operations
    public async Task<List<WorkoutEntry>> GetWorkoutEntriesAsync()
    {
        return await _database.Table<WorkoutEntry>().ToListAsync();
    }
    public async Task AddWorkoutEntryAsync(WorkoutEntry workout)
    {
        await _database.InsertAsync(workout);
    }
    public async Task DeleteWorkoutEntryAsync(WorkoutEntry workout)
    {
        await _database.DeleteAsync(workout);
    }
    // profile operations
    public async Task<UserProfile?> GetUserProfileAsync()
    {
        return await _database.FindAsync<UserProfile>(1);
    }
    public async Task SaveUserProfileAsync(UserProfile profile)
    {
        profile.Id = 1;
        await _database.InsertOrReplaceAsync(profile);
    }
}
