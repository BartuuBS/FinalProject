using System.Diagnostics;
using BartuBaturSevindikFinalProject.Services;
using SQLite;

namespace BartuBaturSevindikFinalProject;

public partial class App : Application
{
    private readonly IFitTrackRepository _repository;

    public App(IFitTrackRepository repository)
    {
        InitializeComponent();
        _repository = repository;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new ContentPage());

        _ = InitializeAppAsync(window);

        return window;
    }

    private async Task InitializeAppAsync(Window window)
    {
        try
        {
            await _repository.InitializeAsync();
        }
        catch (SQLiteException ex)
        {
            // open the app anyway because each page shows its own error message
            Debug.WriteLine(ex);
        }

        window.Page = new AppShell();
    }
}