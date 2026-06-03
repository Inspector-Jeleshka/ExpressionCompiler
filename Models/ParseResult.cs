namespace ExpressionCompiler.Models;

public record ParseResult(
	bool IsSuccess,
	string? RootPlace,
	IReadOnlyList<Quadruple> Quadruples,
	IReadOnlyList<Diagnostic> Diagnostics
	);
