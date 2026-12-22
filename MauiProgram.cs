using Microsoft.Extensions.Logging;
using BartuBaturSevindikFinalProject.Services;
using BartuBaturSevindikFinalProject.ViewModels;
using BartuBaturSevindikFinalProject.Views;
namespace BartuBaturSevindikFinalProject;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});
		
		// database
		builder.Services.AddSingleton<IFitTrackRepository, SqliteFitTrackRepository>();

		// main page and its ViewModel
		builder.Services.AddSingleton<MainPageViewModel>();
		builder.Services.AddSingleton<MainPage>();

		// nutrition page and its ViewModel
		builder.Services.AddSingleton<NutritionPageViewModel>();
		builder.Services.AddSingleton<NutritionPage>();

		// workout page and its ViewModel
		builder.Services.AddSingleton<WorkoutPageViewModel>();
		builder.Services.AddSingleton<WorkoutPage>();

		// profile page and its ViewModel
		builder.Services.AddSingleton<ProfilePageViewModel>();
		builder.Services.AddSingleton<ProfilePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
