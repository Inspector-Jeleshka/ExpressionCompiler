using ExpressionCompiler.Services;
using ExpressionCompiler.ViewModels;
using ExpressionCompiler.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ExpressionCompiler;

public partial class App : Application
{
	private IServiceProvider? _serviceProvider;

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);


		var services = new ServiceCollection();

		services.AddSingleton<MainViewModel>();

		services.AddTransient<ILexer, Lexer>();
		services.AddTransient<IParser, Parser>();
		services.AddTransient<IRPNService, RPNService>();
		services.AddTransient<MainWindow>();

		_serviceProvider = services.BuildServiceProvider();

		var mainWindow = _serviceProvider.GetService<MainWindow>();
		mainWindow?.Show();
	}
}
