namespace BartuBaturSevindikFinalProject.Views;
 
public partial class MainPage : ContentPage
{
    // ===== constructor =====
    public MainPage()
    {
        InitializeComponent();
    }
 
    // ===== quick access buttons =====
    private async void OnNutritionClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//NutritionPage");
    }
 
    private async void OnWorkoutClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WorkoutPage");
    }
 
    // ===== navbar buttons =====
    private async void OnHomeClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
 
    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }
}
 