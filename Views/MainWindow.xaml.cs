using ExpressionCompiler.ViewModels;
using System.Windows;

namespace ExpressionCompiler.Views;

public partial class MainWindow : Window
{
	public MainWindow(MainViewModel mainVM)
	{
		InitializeComponent();

		DataContext = mainVM;
	}
}