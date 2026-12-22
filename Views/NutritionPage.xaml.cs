namespace BartuBaturSevindikFinalProject.Views;
public partial class NutritionPage : ContentPage
{
    public NutritionPage()
    {
        InitializeComponent();
    }
    private async void OnAddFoodClicked(object? sender, EventArgs e)
    {
        string foodName = FoodNameEntry.Text;
        string caloriesText = CaloriesEntry.Text;
        string proteinText = ProteinEntry.Text;
        string? meal = MealPicker.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(meal))
        {
            await DisplayAlertAsync("Warning", "Please select a meal.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(foodName) ||
            !double.TryParse(caloriesText, out double calories) ||
            !double.TryParse(proteinText, out double protein) ||
            string.IsNullOrEmpty(meal))
        {
            await DisplayAlertAsync(
                "Error",
                "Please fill in all fields correctly.",
                "OK");
            return;
        }

        FoodList.Children.Clear();
        FoodList.Children.Add(new Label
        {
            Text = $"{foodName} - {calories} kcal - {protein} g protein ({meal})",
            TextColor = Color.FromArgb("#DAFFEF"),
            FontSize = 14
        });
        FoodNameEntry.Text = "";
        CaloriesEntry.Text = "";
        ProteinEntry.Text = "";
        MealPicker.SelectedItem = null;
    }
}
