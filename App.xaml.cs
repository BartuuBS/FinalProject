using BartuBaturSevindikFinalProject.Services;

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
        await _repository.InitializeAsync();

        window.Page = new AppShell(_repository);
    }
}