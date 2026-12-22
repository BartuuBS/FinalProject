using BartuBaturSevindikFinalProject.Services;
using BartuBaturSevindikFinalProject.Views;

namespace BartuBaturSevindikFinalProject;

public partial class AppShell : Shell
{
    public AppShell(IFitTrackRepository repository)
    {
        InitializeComponent();

        // ===== pages that need the database =====
        DashboardShellContent.ContentTemplate =
            new DataTemplate(() => new MainPage(repository));

        NutritionShellContent.ContentTemplate =
            new DataTemplate(() => new NutritionPage(repository));

        WorkoutShellContent.ContentTemplate =
            new DataTemplate(() => new WorkoutPage(repository));

        ProfileShellContent.ContentTemplate =
            new DataTemplate(() => new ProfilePage(repository));
    }
}
