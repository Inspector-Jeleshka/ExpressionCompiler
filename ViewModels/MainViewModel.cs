using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpressionCompiler.Models;
using ExpressionCompiler.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace ExpressionCompiler.ViewModels;

public partial class MainViewModel : ObservableObject
{
	private readonly ILexer _lexer;
	private readonly IParser _parser;
	private readonly IRPNService _rpnService;

	public MainViewModel(ILexer lexer, IParser parser, IRPNService rpnService)
	{
		(_lexer, _parser, _rpnService) = (lexer, parser, rpnService);
	}

	[ObservableProperty]
	public partial string Source { get; set; } = "12 * (3 + 44)";
	[ObservableProperty]
	public partial string Status { get; set; } = "Введите выражение и нажмите «Анализировать».";
	[ObservableProperty]
	public partial string RPN { get; set; } = string.Empty;
	[ObservableProperty]
	public partial string Calculation { get; set; } = string.Empty;

	public ObservableCollection<Token> Tokens { get; } = new();
	public ObservableCollection<Diagnostic> Diagnostics { get; } = new();
	public ObservableCollection<Quadruple> Quadruples { get; } = new();


	[RelayCommand]
	private void Analyze()
	{
		Tokens.Clear();
		Diagnostics.Clear();
		Quadruples.Clear();

		RPN = string.Empty;
		Calculation = string.Empty;

		var source = Source ?? string.Empty;

		var lexerResult = _lexer.Analyze(source);

		foreach (var token in lexerResult.Tokens.Where(t => t.Type != TokenType.End))
			Tokens.Add(token);

		foreach (var diagnostic in lexerResult.Diagnostics)
			Diagnostics.Add(diagnostic);

		var parseResult = _parser.Parse(lexerResult.Tokens);

		foreach (var diagnostic in parseResult.Diagnostics)
			Diagnostics.Add(diagnostic);

		var hasLexerErrors = lexerResult.Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
		var hasParserErrors = parseResult.Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);

		if (hasLexerErrors || hasParserErrors)
		{
			Status = BuildErrorStatus(hasLexerErrors, hasParserErrors);
			return;
		}

		foreach (var quadruple in parseResult.Quadruples)
			Quadruples.Add(quadruple);

		var rpnResult = _rpnService.BuildAndEvaluate(lexerResult.Tokens);

		foreach (var diagnostic in rpnResult.Diagnostics)
			Diagnostics.Add(diagnostic);

		RPN = rpnResult.AsText;
		Calculation = rpnResult.Value?.ToString() ?? string.Empty;

		if (rpnResult.Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
		{
			Status = "Синтаксический разбор корректен, тетрады построены, но вычисление ПОЛИЗ завершилось ошибкой.";
			return;
		}

		if (rpnResult.Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Warning))
		{
			Status = "Синтаксический разбор корректен, тетрады построены. ПОЛИЗ не вычислялся из-за ограничений задания.";
			return;
		}

		Status = "Разбор корректен: тетрады, ПОЛИЗ и значение построены.";
	}

	private static string BuildErrorStatus(bool hasLexerErrors, bool hasParserErrors)
		=> (hasLexerErrors, hasParserErrors) switch
	{
		(true, true) => "Есть лексические и синтаксические ошибки. Тетрады и ПОЛИЗ не строятся.",
		(true, false) => "Есть лексические ошибки. Тетрады и ПОЛИЗ не строятся.",
		(false, true) => "Есть синтаксические ошибки. Тетрады и ПОЛИЗ не строятся.",
		_ => throw new InvalidOperationException()
	};

	[RelayCommand]
	private void Clear()
	{
		Source = string.Empty;

		Tokens.Clear();
		Diagnostics.Clear();
		Quadruples.Clear();

		RPN = string.Empty;
		Calculation = string.Empty;
		Status = "Очищено.";
	}
}
